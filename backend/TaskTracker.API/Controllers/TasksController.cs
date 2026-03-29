// =============================================================================
// TasksController.cs — REST API for task operations (the busiest controller)
// =============================================================================
// 💡 WHY THIS IS THE LARGEST CONTROLLER: Tasks are the core entity.
// This controller handles full CRUD + filtering + status updates.
//
// Notice the PATCH endpoint for status — this follows REST best practices:
// - PUT = replace the entire resource (all fields required)
// - PATCH = partial update (only the fields you want to change)
// =============================================================================

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public TasksController(
            ITaskRepository repository,
            IEmployeeRepository employeeRepository,
            IMapper mapper)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        // GET /api/tasks?status=InProgress&priority=High&employeeId=1&page=1&pageSize=20
        /// <summary>
        /// Gets a paginated, filtered, sorted list of tasks.
        /// This is the most data-heavy endpoint — optimized in Phase 3.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResponse<TaskDto>>> GetAll([FromQuery] TaskQueryParameters parameters)
        {
            var (items, totalCount) = await _repository.GetAllAsync(parameters);
            var dtos = _mapper.Map<IEnumerable<TaskDto>>(items);

            var totalPages = (int)Math.Ceiling((double)totalCount / parameters.PageSize);

            var response = new PagedResponse<TaskDto>
            {
                Data = dtos.ToList(),
                Success = true,
                Pagination = new PaginationMeta
                {
                    CurrentPage = parameters.Page,
                    PageSize = parameters.PageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasNext = parameters.Page < totalPages,
                    HasPrevious = parameters.Page > 1
                }
            };

            return Ok(response);
        }

        // GET /api/tasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<TaskDto>>> GetById(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
            {
                return NotFound(ApiResponse<TaskDto>.ErrorResponse(
                    $"Task with ID {id} was not found."));
            }

            var dto = _mapper.Map<TaskDto>(task);
            return Ok(ApiResponse<TaskDto>.SuccessResponse(dto));
        }

        // POST /api/tasks
        [HttpPost]
        public async Task<ActionResult<ApiResponse<TaskDto>>> Create([FromBody] CreateTaskDto createDto)
        {
            // Validate that the assigned employee exists
            if (!await _employeeRepository.ExistsAsync(createDto.AssignedToEmployeeId))
            {
                return BadRequest(ApiResponse<TaskDto>.ErrorResponse(
                    $"Employee with ID {createDto.AssignedToEmployeeId} does not exist."));
            }

            // Validate due date is in the future
            // ⚠️ COMMON MISTAKE: Not validating dates. Users WILL try to set past due dates.
            if (createDto.DueDate <= DateTime.UtcNow)
            {
                return BadRequest(ApiResponse<TaskDto>.ErrorResponse(
                    "Due date must be in the future."));
            }

            var task = _mapper.Map<TaskItem>(createDto);
            var created = await _repository.CreateAsync(task);
            var dto = _mapper.Map<TaskDto>(created);

            return CreatedAtAction(
                nameof(GetById),
                new { id = dto.Id },
                ApiResponse<TaskDto>.SuccessResponse(dto, "Task created successfully."));
        }

        // PUT /api/tasks/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<TaskDto>>> Update(int id, [FromBody] UpdateTaskDto updateDto)
        {
            // Validate employee exists
            if (!await _employeeRepository.ExistsAsync(updateDto.AssignedToEmployeeId))
            {
                return BadRequest(ApiResponse<TaskDto>.ErrorResponse(
                    $"Employee with ID {updateDto.AssignedToEmployeeId} does not exist."));
            }

            var task = _mapper.Map<TaskItem>(updateDto);
            var updated = await _repository.UpdateAsync(id, task);

            if (updated == null)
            {
                return NotFound(ApiResponse<TaskDto>.ErrorResponse(
                    $"Task with ID {id} was not found."));
            }

            var dto = _mapper.Map<TaskDto>(updated);
            return Ok(ApiResponse<TaskDto>.SuccessResponse(dto, "Task updated successfully."));
        }

        // PATCH /api/tasks/5/status
        /// <summary>
        /// Updates only the task status. Creates an audit log entry.
        /// This is the most frequently used endpoint — employees use it
        /// to move tasks through the workflow.
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult<ApiResponse<TaskDto>>> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto statusDto)
        {
            var updated = await _repository.UpdateStatusAsync(id, statusDto.Status);

            if (updated == null)
            {
                return NotFound(ApiResponse<TaskDto>.ErrorResponse(
                    $"Task with ID {id} was not found."));
            }

            var dto = _mapper.Map<TaskDto>(updated);
            return Ok(ApiResponse<TaskDto>.SuccessResponse(dto, $"Task status updated to {statusDto.Status}."));
        }

        // DELETE /api/tasks/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(
                    $"Task with ID {id} was not found."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null!, "Task deleted successfully."));
        }

        // GET /api/tasks/employee/5
        /// <summary>
        /// Gets all tasks assigned to a specific employee.
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetByEmployee(int employeeId)
        {
            if (!await _employeeRepository.ExistsAsync(employeeId))
            {
                return NotFound(ApiResponse<IEnumerable<TaskDto>>.ErrorResponse(
                    $"Employee with ID {employeeId} was not found."));
            }

            var tasks = await _repository.GetByEmployeeIdAsync(employeeId);
            var dtos = _mapper.Map<IEnumerable<TaskDto>>(tasks);
            return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(dtos));
        }

        // GET /api/tasks/overdue
        /// <summary>
        /// Gets all overdue tasks (past due date and not completed).
        /// </summary>
        [HttpGet("overdue")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> GetOverdue()
        {
            var tasks = await _repository.GetOverdueTasksAsync();
            var dtos = _mapper.Map<IEnumerable<TaskDto>>(tasks);
            return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(dtos));
        }
    }
}
