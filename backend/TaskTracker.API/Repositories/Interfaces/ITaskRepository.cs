using TaskTracker.API.DTOs;
using TaskTracker.API.Models;

namespace TaskTracker.API.Repositories.Interfaces
{
    /// <summary>
    /// Contract for task data operations.
    /// </summary>
    public interface ITaskRepository
    {
        Task<(IEnumerable<TaskItem> Items, int TotalCount)> GetAllAsync(TaskQueryParameters parameters);
        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> CreateAsync(TaskItem task);
        Task<TaskItem?> UpdateAsync(int id, TaskItem task);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<TaskItem>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<TaskItem>> GetOverdueTasksAsync();
        Task<TaskItem?> UpdateStatusAsync(int id, Models.Enums.TaskItemStatus newStatus, int? changedByUserId = null);
    }
}
