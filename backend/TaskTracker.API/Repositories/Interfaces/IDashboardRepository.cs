using TaskTracker.API.DTOs;

namespace TaskTracker.API.Repositories.Interfaces
{
    /// <summary>
    /// Contract for dashboard aggregation operations.
    /// </summary>
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetSummaryAsync();
        Task<IEnumerable<DepartmentStatsDto>> GetDepartmentStatsAsync();
        Task<IEnumerable<ActivityDto>> GetRecentActivityAsync(int count = 10);
    }
}
