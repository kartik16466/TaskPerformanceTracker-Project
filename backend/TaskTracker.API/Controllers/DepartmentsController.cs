// =============================================================================
// DepartmentController.cs — REST API for department operations
// =============================================================================
// 💡 WHY CONTROLLERS MATTER: Controllers are the "front door" of your API.
// They receive HTTP requests, validate input, call the repository, and
// return properly formatted HTTP responses.
//
// KEY PRINCIPLES:
// 1. Controllers should be THIN — no business logic, just orchestration
// 2. Always return proper HTTP status codes (200, 201, 404, 400, 500)
// 3. Always return consistent response format (ApiResponse<T>)
// 4. Validate input BEFORE calling the repository
//
// ⚠️ COMMON MISTAKE: Putting business logic in controllers.
// Controllers should ONLY: validate → call repo → format response.
// Business logic lives in repositories or service classes.
// =============================================================================

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Controllers
{
    // [Route("api/[controller]")] means this controller handles /api/departments
    // [controller] is replaced with the class name minus "Controller"
    [Route("api/[controller]")]
    [ApiController] // Enables automatic model validation and 400 responses
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;

        // Constructor injection — ASP.NET Core provides these automatically
        public DepartmentsController(IDepartmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // GET /api/departments
        /// <summary>
        /// Gets all departments with employee counts.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<DepartmentDto>>>> GetAll()
        {
            var departments = await _repository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<DepartmentDto>>(departments);
            return Ok(ApiResponse<IEnumerable<DepartmentDto>>.SuccessResponse(dtos));
        }

        // GET /api/departments/5
        /// <summary>
        /// Gets a single department by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> GetById(int id)
        {
            var department = await _repository.GetByIdAsync(id);
            if (department == null)
            {
                return NotFound(ApiResponse<DepartmentDto>.ErrorResponse(
                    $"Department with ID {id} was not found."));
            }

            var dto = _mapper.Map<DepartmentDto>(department);
            return Ok(ApiResponse<DepartmentDto>.SuccessResponse(dto));
        }

        // POST /api/departments
        /// <summary>
        /// Creates a new department.
        /// Returns 201 Created with the new department data.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create([FromBody] CreateDepartmentDto createDto)
        {
            // Check for duplicate name BEFORE creating
            if (await _repository.NameExistsAsync(createDto.Name))
            {
                return Conflict(ApiResponse<DepartmentDto>.ErrorResponse(
                    $"A department with the name '{createDto.Name}' already exists."));
            }

            var department = _mapper.Map<Department>(createDto);
            var created = await _repository.CreateAsync(department);
            var dto = _mapper.Map<DepartmentDto>(created);

            // CreatedAtAction returns 201 with a Location header pointing to the new resource
            // 💡 WHY 201 not 200: HTTP spec says "201 Created" when a new resource is made.
            // The Location header tells the client WHERE to find the new resource.
            return CreatedAtAction(
                nameof(GetById),
                new { id = dto.Id },
                ApiResponse<DepartmentDto>.SuccessResponse(dto, "Department created successfully."));
        }

        // PUT /api/departments/5
        /// <summary>
        /// Updates an existing department.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<DepartmentDto>>> Update(int id, [FromBody] UpdateDepartmentDto updateDto)
        {
            // Check for duplicate name (exclude current department)
            if (await _repository.NameExistsAsync(updateDto.Name, id))
            {
                return Conflict(ApiResponse<DepartmentDto>.ErrorResponse(
                    $"A department with the name '{updateDto.Name}' already exists."));
            }

            var department = _mapper.Map<Department>(updateDto);
            var updated = await _repository.UpdateAsync(id, department);

            if (updated == null)
            {
                return NotFound(ApiResponse<DepartmentDto>.ErrorResponse(
                    $"Department with ID {id} was not found."));
            }

            var dto = _mapper.Map<DepartmentDto>(updated);
            return Ok(ApiResponse<DepartmentDto>.SuccessResponse(dto, "Department updated successfully."));
        }

        // DELETE /api/departments/5
        /// <summary>
        /// Deletes a department. Fails if employees are assigned to it.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse(
                        $"Department with ID {id} was not found."));
                }

                return Ok(ApiResponse<object>.SuccessResponse(null!, "Department deleted successfully."));
            }
            catch (DbUpdateException)
            {
                // This happens when trying to delete a department that has employees
                // (because of the Restrict delete behavior we configured)
                return Conflict(ApiResponse<object>.ErrorResponse(
                    "Cannot delete this department because it has employees assigned to it. " +
                    "Please reassign or remove all employees first."));
            }
        }
    }
}
