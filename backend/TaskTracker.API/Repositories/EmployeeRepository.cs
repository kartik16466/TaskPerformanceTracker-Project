// =============================================================================
// EmployeeRepository.cs — Employee data access + performance calculations
// =============================================================================
// 💡 WHY THIS IS IMPORTANT: This repository contains the performance
// calculation logic — the core business value of this application.
// The performance score formula is:
//   Score = (CompletionRate × 0.5) + (OnTimeRate × 0.3) + (SpeedBonus × 0.2)
//
// This makes the application more than a CRUD app — it demonstrates
// real business logic and data aggregation.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Models.Enums;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets paginated, searchable list of employees.
        /// Returns a tuple of (items, totalCount) for pagination.
        /// </summary>
        public async Task<(IEnumerable<Employee> Items, int TotalCount)> GetAllAsync(QueryParameters parameters)
        {
            // Start building the query — nothing executes until ToListAsync()
            // 💡 WHY: IQueryable builds a query tree. EF Core translates the
            // ENTIRE tree into a single SQL query. This means filtering, sorting,
            // and paging ALL happen in SQL Server, not in C# memory.
            var query = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            // Apply search filter (if provided)
            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var searchLower = parameters.Search.ToLower();
                query = query.Where(e =>
                    e.FirstName.ToLower().Contains(searchLower) ||
                    e.LastName.ToLower().Contains(searchLower) ||
                    e.Email.ToLower().Contains(searchLower));
            }

            // Get total count BEFORE pagination (needed for pagination metadata)
            var totalCount = await query.CountAsync();

            // Apply sorting
            query = parameters.SortBy?.ToLower() switch
            {
                "name" => parameters.SortOrder == "asc"
                    ? query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName)
                    : query.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName),
                "email" => parameters.SortOrder == "asc"
                    ? query.OrderBy(e => e.Email)
                    : query.OrderByDescending(e => e.Email),
                "department" => parameters.SortOrder == "asc"
                    ? query.OrderBy(e => e.Department!.Name)
                    : query.OrderByDescending(e => e.Department!.Name),
                "dateofjoining" => parameters.SortOrder == "asc"
                    ? query.OrderBy(e => e.DateOfJoining)
                    : query.OrderByDescending(e => e.DateOfJoining),
                _ => query.OrderByDescending(e => e.CreatedAt) // Default sort
            };

            // Apply pagination
            // .Skip() = how many rows to skip (for page 2 with size 20, skip 20)
            // .Take() = how many rows to return (page size)
            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            employee.CreatedAt = DateTime.UtcNow;
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Reload with Department included for the response
            return (await GetByIdAsync(employee.Id))!;
        }

        public async Task<Employee?> UpdateAsync(int id, Employee employee)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return null;

            existing.FirstName = employee.FirstName;
            existing.LastName = employee.LastName;
            existing.Email = employee.Email;
            existing.DepartmentId = employee.DepartmentId;
            existing.DateOfJoining = employee.DateOfJoining;
            existing.IsActive = employee.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Reload with Department for response
            return await GetByIdAsync(id);
        }

        /// <summary>
        /// Soft-deletes an employee (sets IsActive = false).
        /// 💡 WHY soft delete: We can't hard-delete because tasks reference this employee.
        /// Soft-deleting preserves historical data while hiding the employee from active lists.
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.IsActive = false;
            employee.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _context.Employees
                .AnyAsync(e => e.Email.ToLower() == email.ToLower() &&
                               (!excludeId.HasValue || e.Id != excludeId.Value));
        }

        /// <summary>
        /// Calculates performance metrics for a single employee.
        /// This is the CORE BUSINESS LOGIC of the application.
        /// </summary>
        public async Task<PerformanceDto> GetPerformanceAsync(int employeeId)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == employeeId);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

            // Get all tasks assigned to this employee
            var tasks = await _context.Tasks
                .Where(t => t.AssignedToEmployeeId == employeeId)
                .AsNoTracking()
                .ToListAsync();

            return CalculatePerformance(employee, tasks);
        }

        /// <summary>
        /// Gets performance metrics for ALL active employees.
        /// Used by the Performance page to show the leaderboard.
        /// </summary>
        public async Task<IEnumerable<PerformanceDto>> GetAllPerformanceAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.IsActive)
                .AsNoTracking()
                .ToListAsync();

            var allTasks = await _context.Tasks
                .AsNoTracking()
                .ToListAsync();

            var performanceList = new List<PerformanceDto>();

            foreach (var employee in employees)
            {
                var employeeTasks = allTasks.Where(t => t.AssignedToEmployeeId == employee.Id).ToList();
                performanceList.Add(CalculatePerformance(employee, employeeTasks));
            }

            // Sort by performance score descending (best performers first)
            return performanceList.OrderByDescending(p => p.PerformanceScore);
        }

        /// <summary>
        /// Core performance calculation logic.
        /// 
        /// FORMULA:
        ///   PerformanceScore = (CompletionRate × 0.5) + (OnTimeRate × 0.3) + (SpeedBonus × 0.2)
        ///   
        ///   CompletionRate = (Completed / Total) × 100
        ///   OnTimeRate     = (CompletedOnTime / Completed) × 100
        ///   SpeedBonus     = max(0, 100 - (AvgCompletionDays × 10))
        ///
        /// 💡 WHY THIS FORMULA:
        /// - CompletionRate (50% weight): Most important — are tasks getting done?
        /// - OnTimeRate (30% weight): Are they done before the deadline?
        /// - SpeedBonus (20% weight): How fast? Faster = higher bonus (diminishing returns)
        /// </summary>
        private PerformanceDto CalculatePerformance(Employee employee, List<TaskItem> tasks)
        {
            var totalAssigned = tasks.Count;
            var completed = tasks.Count(t => t.Status == TaskItemStatus.Completed);
            var inProgress = tasks.Count(t => t.Status == TaskItemStatus.InProgress);
            var overdue = tasks.Count(t => t.Status == TaskItemStatus.Overdue ||
                (t.Status != TaskItemStatus.Completed && t.DueDate < DateTime.UtcNow));
            var notStarted = tasks.Count(t => t.Status == TaskItemStatus.NotStarted);

            // Completion rate: what percentage of assigned tasks are completed?
            double completionRate = totalAssigned > 0
                ? (double)completed / totalAssigned * 100
                : 0;

            // On-time rate: of completed tasks, how many were completed before the due date?
            var completedOnTime = tasks.Count(t =>
                t.Status == TaskItemStatus.Completed &&
                t.CompletedAt.HasValue &&
                t.CompletedAt.Value <= t.DueDate);

            double onTimeRate = completed > 0
                ? (double)completedOnTime / completed * 100
                : 0;

            // Average completion days: how long does it typically take to complete a task?
            double avgCompletionDays = 0;
            var completedTasks = tasks.Where(t =>
                t.Status == TaskItemStatus.Completed && t.CompletedAt.HasValue).ToList();

            if (completedTasks.Any())
            {
                avgCompletionDays = completedTasks
                    .Average(t => (t.CompletedAt!.Value - t.CreatedAt).TotalDays);
            }

            // Speed bonus: faster completion → higher bonus (max 100, min 0)
            double speedBonus = Math.Max(0, 100 - (avgCompletionDays * 10));

            // Final performance score (0-100 scale)
            double performanceScore = (completionRate * 0.5) + (onTimeRate * 0.3) + (speedBonus * 0.2);

            return new PerformanceDto
            {
                EmployeeId = employee.Id,
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                DepartmentName = employee.Department?.Name ?? "",
                TotalAssigned = totalAssigned,
                Completed = completed,
                InProgress = inProgress,
                Overdue = overdue,
                NotStarted = notStarted,
                CompletionRate = Math.Round(completionRate, 1),
                OnTimeRate = Math.Round(onTimeRate, 1),
                AverageCompletionDays = Math.Round(avgCompletionDays, 1),
                PerformanceScore = Math.Round(performanceScore, 1)
            };
        }
    }
}
