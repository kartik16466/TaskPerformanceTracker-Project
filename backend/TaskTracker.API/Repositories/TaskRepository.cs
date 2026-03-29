// =============================================================================
// TaskRepository.cs — Task data access with filtering, sorting, and pagination
// =============================================================================
// 💡 WHY THIS IS THE MOST COMPLEX REPOSITORY: The Tasks table is where
// most queries happen, and it's the target of our Phase 3 SQL optimization.
//
// Key patterns demonstrated here:
// 1. Dynamic filtering — building WHERE clauses based on query parameters
// 2. Dynamic sorting — building ORDER BY clauses at runtime
// 3. Server-side pagination — OFFSET/FETCH in SQL Server
// 4. Audit logging — recording status changes in TaskStatusLogs
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Models.Enums;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets tasks with filtering, sorting, and pagination.
        /// This is the most query-intensive method — optimized with indexes in Phase 3.
        /// </summary>
        public async Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetAllAsync(TaskQueryParameters parameters)
        {
            // Start with base query including the assigned employee
            var query = _context.Tasks
                .Include(t => t.AssignedToEmployee)
                .AsQueryable();

            // ==================== APPLY FILTERS ====================
            // Each filter narrows the result set. SQL Server uses our indexes
            // to efficiently find matching rows without scanning the entire table.

            // Filter by status (uses IX_Tasks_Status index)
            if (parameters.Status.HasValue)
            {
                query = query.Where(t => t.Status == parameters.Status.Value);
            }

            // Filter by priority
            if (parameters.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == parameters.Priority.Value);
            }

            // Filter by assigned employee (uses IX_Tasks_AssignedToEmployeeId index)
            if (parameters.EmployeeId.HasValue)
            {
                query = query.Where(t => t.AssignedToEmployeeId == parameters.EmployeeId.Value);
            }

            // Filter by date range (uses IX_Tasks_DueDate index)
            if (parameters.FromDate.HasValue)
            {
                query = query.Where(t => t.DueDate >= parameters.FromDate.Value);
            }
            if (parameters.ToDate.HasValue)
            {
                query = query.Where(t => t.DueDate <= parameters.ToDate.Value);
            }

            // Search in title and description
            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var searchLower = parameters.Search.ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(searchLower) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchLower)));
            }

            // Get total count AFTER filtering but BEFORE pagination
            // 💡 WHY: The frontend needs total count to calculate pages
            var totalCount = await query.CountAsync();

            // ==================== APPLY SORTING ====================
            query = parameters.SortBy?.ToLower() switch
            {
                "title" => parameters.SortOrder == "asc"
                    ? query.OrderBy(t => t.Title)
                    : query.OrderByDescending(t => t.Title),
                "priority" => parameters.SortOrder == "asc"
                    ? query.OrderBy(t => t.Priority)
                    : query.OrderByDescending(t => t.Priority),
                "status" => parameters.SortOrder == "asc"
                    ? query.OrderBy(t => t.Status)
                    : query.OrderByDescending(t => t.Status),
                "duedate" => parameters.SortOrder == "asc"
                    ? query.OrderBy(t => t.DueDate)
                    : query.OrderByDescending(t => t.DueDate),
                "assignee" => parameters.SortOrder == "asc"
                    ? query.OrderBy(t => t.AssignedToEmployee!.FirstName)
                    : query.OrderByDescending(t => t.AssignedToEmployee!.FirstName),
                _ => query.OrderByDescending(t => t.CreatedAt) // Default: newest first
            };

            // ==================== APPLY PAGINATION ====================
            var items = await query
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .AsNoTracking()
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _context.Tasks
                .Include(t => t.AssignedToEmployee)
                .Include(t => t.StatusLogs) // Include audit trail
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            task.CreatedAt = DateTime.UtcNow;
            task.Status = TaskItemStatus.NotStarted;

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Reload with navigation properties for response
            return (await GetByIdAsync(task.Id))!;
        }

        public async Task<TaskItem?> UpdateAsync(int id, TaskItem task)
        {
            var existing = await _context.Tasks.FindAsync(id);
            if (existing == null) return null;

            // Check if status changed — if so, create audit log entry
            if (existing.Status != task.Status)
            {
                _context.TaskStatusLogs.Add(new TaskStatusLog
                {
                    TaskId = id,
                    OldStatus = existing.Status,
                    NewStatus = task.Status,
                    ChangedAt = DateTime.UtcNow,
                    ChangedByUserId = task.CreatedByUserId // The user making the change
                });

                // If status changed to Completed, record the completion time
                if (task.Status == TaskItemStatus.Completed)
                {
                    existing.CompletedAt = DateTime.UtcNow;
                }
                // If status changed FROM Completed, clear the completion time
                else if (existing.Status == TaskItemStatus.Completed)
                {
                    existing.CompletedAt = null;
                }
            }

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Priority = task.Priority;
            existing.Status = task.Status;
            existing.DueDate = task.DueDate;
            existing.AssignedToEmployeeId = task.AssignedToEmployeeId;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Tasks.AnyAsync(t => t.Id == id);
        }

        /// <summary>
        /// Gets all tasks for a specific employee.
        /// Uses IX_Tasks_AssignedToEmployeeId index for fast lookup.
        /// </summary>
        public async Task<IEnumerable<TaskItem>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Tasks
                .Include(t => t.AssignedToEmployee)
                .Where(t => t.AssignedToEmployeeId == employeeId)
                .OrderByDescending(t => t.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Gets all overdue tasks (past due date and not completed).
        /// Uses IX_Tasks_Status_DueDate composite index.
        /// </summary>
        public async Task<IEnumerable<TaskItem>> GetOverdueTasksAsync()
        {
            return await _context.Tasks
                .Include(t => t.AssignedToEmployee)
                .Where(t => t.Status != TaskItemStatus.Completed && t.DueDate < DateTime.UtcNow)
                .OrderBy(t => t.DueDate) // Most overdue first
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Updates ONLY the status of a task (PATCH operation).
        /// Creates an audit log entry for the status change.
        /// 
        /// 💡 WHY a separate method: Updating just the status is the most
        /// common operation employees perform. A dedicated PATCH endpoint
        /// is cleaner than requiring a full PUT with all fields.
        /// </summary>
        public async Task<TaskItem?> UpdateStatusAsync(int id, TaskItemStatus newStatus, int? changedByUserId = null)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return null;

            var oldStatus = task.Status;

            // Don't create a log if the status didn't actually change
            if (oldStatus == newStatus) return await GetByIdAsync(id);

            // Create audit log
            _context.TaskStatusLogs.Add(new TaskStatusLog
            {
                TaskId = id,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedAt = DateTime.UtcNow,
                ChangedByUserId = changedByUserId
            });

            // Update the task
            task.Status = newStatus;
            task.UpdatedAt = DateTime.UtcNow;

            if (newStatus == TaskItemStatus.Completed)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (oldStatus == TaskItemStatus.Completed)
            {
                task.CompletedAt = null; // Reopened — clear completion time
            }

            await _context.SaveChangesAsync();
            return await GetByIdAsync(id);
        }
    }
}
