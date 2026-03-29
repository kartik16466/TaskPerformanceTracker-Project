// =============================================================================
// DashboardRepository.cs — Aggregation queries for the dashboard
// =============================================================================
// 💡 WHY WE DO THIS: The dashboard is the most data-heavy page.
// It aggregates data across multiple tables. These queries are prime
// candidates for SQL optimization in Phase 3.
//
// Key technique: We use LINQ GroupBy to generate GROUP BY SQL queries.
// EF Core translates these into efficient SQL — the aggregation happens
// in SQL Server, not in C# memory.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models.Enums;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets overall task and employee statistics for the dashboard.
        /// Executes multiple COUNT queries efficiently.
        /// </summary>
        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            // 💡 We run all counts in parallel-ish fashion via EF Core
            // Each count generates a simple SELECT COUNT(*) query
            var totalTasks = await _context.Tasks.CountAsync();
            var completedTasks = await _context.Tasks
                .CountAsync(t => t.Status == TaskItemStatus.Completed);
            var inProgressTasks = await _context.Tasks
                .CountAsync(t => t.Status == TaskItemStatus.InProgress);
            var notStartedTasks = await _context.Tasks
                .CountAsync(t => t.Status == TaskItemStatus.NotStarted);

            // Overdue = past due date AND not completed (includes formally "Overdue" status
            // plus any "InProgress"/"NotStarted" tasks past their due date)
            var overdueTasks = await _context.Tasks
                .CountAsync(t => t.Status != TaskItemStatus.Completed && t.DueDate < DateTime.UtcNow);

            var totalEmployees = await _context.Employees.CountAsync();
            var activeEmployees = await _context.Employees.CountAsync(e => e.IsActive);

            double completionRate = totalTasks > 0
                ? Math.Round((double)completedTasks / totalTasks * 100, 1)
                : 0;

            return new DashboardSummaryDto
            {
                TotalTasks = totalTasks,
                CompletedTasks = completedTasks,
                InProgressTasks = inProgressTasks,
                OverdueTasks = overdueTasks,
                NotStartedTasks = notStartedTasks,
                CompletionRate = completionRate,
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees
            };
        }

        /// <summary>
        /// Gets task statistics grouped by department.
        /// Uses GROUP BY query for efficient aggregation.
        /// </summary>
        public async Task<IEnumerable<DepartmentStatsDto>> GetDepartmentStatsAsync()
        {
            // This LINQ generates a SQL query with JOINs and GROUP BY
            // The computation happens entirely in SQL Server (not in memory)
            var stats = await _context.Departments
                .Select(d => new DepartmentStatsDto
                {
                    DepartmentId = d.Id,
                    DepartmentName = d.Name,
                    EmployeeCount = d.Employees.Count(e => e.IsActive),
                    TotalTasks = d.Employees
                        .SelectMany(e => e.AssignedTasks)
                        .Count(),
                    CompletedTasks = d.Employees
                        .SelectMany(e => e.AssignedTasks)
                        .Count(t => t.Status == TaskItemStatus.Completed)
                })
                .AsNoTracking()
                .ToListAsync();

            // Calculate completion rate in C# (can't divide in SQL without risk of division by zero)
            foreach (var stat in stats)
            {
                stat.CompletionRate = stat.TotalTasks > 0
                    ? Math.Round((double)stat.CompletedTasks / stat.TotalTasks * 100, 1)
                    : 0;
            }

            return stats.OrderByDescending(s => s.CompletionRate);
        }

        /// <summary>
        /// Gets the most recent task status changes for the activity feed.
        /// </summary>
        public async Task<IEnumerable<ActivityDto>> GetRecentActivityAsync(int count = 10)
        {
            var logs = await _context.TaskStatusLogs
                .Include(l => l.TaskItem!)
                    .ThenInclude(t => t.AssignedToEmployee)
                .OrderByDescending(l => l.ChangedAt)
                .Take(count)
                .AsNoTracking()
                .ToListAsync();

            return logs.Select(l => new ActivityDto
            {
                TaskId = l.TaskId,
                TaskTitle = l.TaskItem?.Title ?? "",
                EmployeeName = l.TaskItem?.AssignedToEmployee != null
                    ? $"{l.TaskItem.AssignedToEmployee.FirstName} {l.TaskItem.AssignedToEmployee.LastName}"
                    : "",
                OldStatus = l.OldStatus.ToString(),
                NewStatus = l.NewStatus.ToString(),
                ChangedAt = l.ChangedAt
            });
        }
    }
}
