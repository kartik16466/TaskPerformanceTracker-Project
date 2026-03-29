// =============================================================================
// EmployeesController.cs — REST API for employee operations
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
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public EmployeesController(
            IEmployeeRepository repository,
            IDepartmentRepository departmentRepository,
            IMapper mapper)
        {
            _repository = repository;
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }

        // GET /api/employees?page=1&pageSize=20&search=john&sortBy=name&sortOrder=asc
        /// <summary>
        /// Gets a paginated list of employees with optional search and sorting.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResponse<EmployeeDto>>> GetAll([FromQuery] QueryParameters parameters)
        {
            var (items, totalCount) = await _repository.GetAllAsync(parameters);
            var dtos = _mapper.Map<IEnumerable<EmployeeDto>>(items);

            var totalPages = (int)Math.Ceiling((double)totalCount / parameters.PageSize);

            var response = new PagedResponse<EmployeeDto>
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

        // GET /api/employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(int id)
        {
            var employee = await _repository.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"Employee with ID {id} was not found."));
            }

            var dto = _mapper.Map<EmployeeDto>(employee);
            return Ok(ApiResponse<EmployeeDto>.SuccessResponse(dto));
        }

        // POST /api/employees
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create([FromBody] CreateEmployeeDto createDto)
        {
            // Validate that the department exists
            if (!await _departmentRepository.ExistsAsync(createDto.DepartmentId))
            {
                return BadRequest(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"Department with ID {createDto.DepartmentId} does not exist."));
            }

            // Check for duplicate email
            if (await _repository.EmailExistsAsync(createDto.Email))
            {
                return Conflict(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"An employee with email '{createDto.Email}' already exists."));
            }

            var employee = _mapper.Map<Employee>(createDto);
            var created = await _repository.CreateAsync(employee);
            var dto = _mapper.Map<EmployeeDto>(created);

            return CreatedAtAction(
                nameof(GetById),
                new { id = dto.Id },
                ApiResponse<EmployeeDto>.SuccessResponse(dto, "Employee created successfully."));
        }

        // PUT /api/employees/5
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(int id, [FromBody] UpdateEmployeeDto updateDto)
        {
            // Validate department exists
            if (!await _departmentRepository.ExistsAsync(updateDto.DepartmentId))
            {
                return BadRequest(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"Department with ID {updateDto.DepartmentId} does not exist."));
            }

            // Check email uniqueness (exclude current employee)
            if (await _repository.EmailExistsAsync(updateDto.Email, id))
            {
                return Conflict(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"Another employee with email '{updateDto.Email}' already exists."));
            }

            var employee = _mapper.Map<Employee>(updateDto);
            var updated = await _repository.UpdateAsync(id, employee);

            if (updated == null)
            {
                return NotFound(ApiResponse<EmployeeDto>.ErrorResponse(
                    $"Employee with ID {id} was not found."));
            }

            var dto = _mapper.Map<EmployeeDto>(updated);
            return Ok(ApiResponse<EmployeeDto>.SuccessResponse(dto, "Employee updated successfully."));
        }

        // DELETE /api/employees/5 (soft delete)
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var result = await _repository.SoftDeleteAsync(id);
            if (!result)
            {
                return NotFound(ApiResponse<object>.ErrorResponse(
                    $"Employee with ID {id} was not found."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(null!, "Employee deactivated successfully."));
        }

        // GET /api/employees/5/performance
        /// <summary>
        /// Gets performance metrics for a specific employee.
        /// </summary>
        [HttpGet("{id}/performance")]
        public async Task<ActionResult<ApiResponse<PerformanceDto>>> GetPerformance(int id)
        {
            try
            {
                var performance = await _repository.GetPerformanceAsync(id);
                return Ok(ApiResponse<PerformanceDto>.SuccessResponse(performance));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<PerformanceDto>.ErrorResponse(ex.Message));
            }
        }

        // GET /api/employees/performance
        /// <summary>
        /// Gets performance metrics for ALL active employees (leaderboard).
        /// </summary>
        [HttpGet("performance")]
        public async Task<ActionResult<ApiResponse<IEnumerable<PerformanceDto>>>> GetAllPerformance()
        {
            var performances = await _repository.GetAllPerformanceAsync();
            return Ok(ApiResponse<IEnumerable<PerformanceDto>>.SuccessResponse(performances));
        }
    }
}
