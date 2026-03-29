// =============================================================================
// DashboardController.cs — REST API for dashboard aggregation data
// =============================================================================

using Microsoft.AspNetCore.Mvc;
using TaskTracker.API.DTOs;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardRepository _repository;

        public DashboardController(IDashboardRepository repository)
        {
            _repository = repository;
        }

        // GET /api/dashboard/summary
        /// <summary>
        /// Gets overall dashboard statistics (total tasks, completed, overdue, etc.)
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<ApiResponse<DashboardSummaryDto>>> GetSummary()
        {
            var summary = await _repository.GetSummaryAsync();
            return Ok(ApiResponse<DashboardSummaryDto>.SuccessResponse(summary));
        }

        // GET /api/dashboard/department-stats
        /// <summary>
        /// Gets task statistics grouped by department.
        /// </summary>
        [HttpGet("department-stats")]
        public async Task<ActionResult<ApiResponse<IEnumerable<DepartmentStatsDto>>>> GetDepartmentStats()
        {
            var stats = await _repository.GetDepartmentStatsAsync();
            return Ok(ApiResponse<IEnumerable<DepartmentStatsDto>>.SuccessResponse(stats));
        }

        // GET /api/dashboard/recent-activity
        /// <summary>
        /// Gets the 10 most recent task status changes.
        /// </summary>
        [HttpGet("recent-activity")]
        public async Task<ActionResult<ApiResponse<IEnumerable<ActivityDto>>>> GetRecentActivity()
        {
            var activity = await _repository.GetRecentActivityAsync();
            return Ok(ApiResponse<IEnumerable<ActivityDto>>.SuccessResponse(activity));
        }
    }
}
