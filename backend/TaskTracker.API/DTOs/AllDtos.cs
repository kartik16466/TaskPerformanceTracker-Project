// =============================================================================
// DTOs — Data Transfer Objects
// =============================================================================
// 💡 WHY WE USE DTOs: DTOs are separate classes that define what data goes
// IN and OUT of your API. They serve three critical purposes:
//
// 1. SECURITY: Your entity models contain fields that should NEVER be sent
//    to the client (e.g., PasswordHash). DTOs let you control exactly what
//    data leaves your API.
//
// 2. FLEXIBILITY: The API shape can differ from the database shape.
//    Example: API returns "FullName" but DB stores "FirstName" + "LastName".
//
// 3. VALIDATION: Input DTOs have stricter validation rules than entities.
//    Example: You require all fields on CREATE, but make some optional on UPDATE.
//
// ⚠️ COMMON MISTAKE: Using your entity models directly as API responses.
// This exposes internal DB structure, navigation properties, and potentially
// sensitive data. ALWAYS use DTOs.
//
// Naming Convention:
//   - XxxDto        = Response DTO (what goes OUT)
//   - CreateXxxDto  = Create request DTO (what comes IN on POST)
//   - UpdateXxxDto  = Update request DTO (what comes IN on PUT)
// =============================================================================

using System.ComponentModel.DataAnnotations;
using TaskTracker.API.Models.Enums;

namespace TaskTracker.API.DTOs
{
    // ======================== API RESPONSE WRAPPER ========================
    // A consistent wrapper for ALL API responses.
    // The frontend always knows: check response.success, read response.data.

    /// <summary>
    /// Standard API response wrapper. All endpoints return this format.
    /// </summary>
    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }

        // Static factory methods for clean controller code
        public static ApiResponse<T> SuccessResponse(T data, string? message = null)
        {
            return new ApiResponse<T> { Data = data, Success = true, Message = message };
        }

        public static ApiResponse<T> ErrorResponse(string message, Dictionary<string, string[]>? errors = null)
        {
            return new ApiResponse<T> { Success = false, Message = message, Errors = errors };
        }
    }

    // ======================== PAGINATION ========================

    /// <summary>
    /// Pagination metadata returned with list endpoints.
    /// </summary>
    public class PaginationMeta
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasNext { get; set; }
        public bool HasPrevious { get; set; }
    }

    /// <summary>
    /// Paginated response wrapper for list endpoints.
    /// </summary>
    public class PagedResponse<T>
    {
        public List<T> Data { get; set; } = new();
        public bool Success { get; set; } = true;
        public string? Message { get; set; }
        public PaginationMeta Pagination { get; set; } = new();
    }

    /// <summary>
    /// Query parameters for filtering, sorting, and pagination.
    /// Used on GET endpoints that return lists.
    /// </summary>
    public class QueryParameters
    {
        private int _pageSize = 20;

        public int Page { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            // Cap at 100 to prevent clients from requesting absurdly large pages
            // 💡 WHY: A client requesting 10,000 items would kill your server
            set => _pageSize = value > 100 ? 100 : value;
        }

        public string? SortBy { get; set; }
        public string SortOrder { get; set; } = "desc";
        public string? Search { get; set; }
    }

    /// <summary>
    /// Extended query parameters for task-specific filtering.
    /// </summary>
    public class TaskQueryParameters : QueryParameters
    {
        public TaskItemStatus? Status { get; set; }
        public Priority? Priority { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    // ======================== DEPARTMENT DTOs ========================

    /// <summary>
    /// Department data returned by the API.
    /// </summary>
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int EmployeeCount { get; set; } // Computed: number of active employees
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Data required to create a new department.
    /// </summary>
    public class CreateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
    }

    /// <summary>
    /// Data required to update a department.
    /// </summary>
    public class UpdateDepartmentDto
    {
        [Required(ErrorMessage = "Department name is required.")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }
    }

    // ======================== EMPLOYEE DTOs ========================

    /// <summary>
    /// Employee data returned by the API.
    /// Notice: No navigation property objects — just the data the frontend needs.
    /// </summary>
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty; // Computed from FirstName + LastName
        public string Email { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty; // Flattened from Department.Name
        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Date of joining is required.")]
        public DateTime DateOfJoining { get; set; }
    }

    public class UpdateEmployeeDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; }
    }

    // ======================== TASK DTOs ========================

    /// <summary>
    /// Task data returned by the API.
    /// Includes flattened employee name and human-readable enum values.
    /// </summary>
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public string PriorityName { get; set; } = string.Empty; // "High", "Low", etc.
        public TaskItemStatus Status { get; set; }
        public string StatusName { get; set; } = string.Empty; // "InProgress", "Completed", etc.
        public DateTime DueDate { get; set; }
        public int AssignedToEmployeeId { get; set; }
        public string AssignedToEmployeeName { get; set; } = string.Empty; // Flattened
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsOverdue { get; set; } // Computed: past due date and not completed
    }

    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Task title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Priority is required.")]
        public Priority Priority { get; set; }

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Task must be assigned to an employee.")]
        public int AssignedToEmployeeId { get; set; }
    }

    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Task title is required.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        public Priority Priority { get; set; }

        [Required]
        public TaskItemStatus Status { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public int AssignedToEmployeeId { get; set; }
    }

    /// <summary>
    /// Used for PATCH /api/tasks/{id}/status — updates only the status.
    /// </summary>
    public class UpdateTaskStatusDto
    {
        [Required(ErrorMessage = "Status is required.")]
        public TaskItemStatus Status { get; set; }
    }

    // ======================== DASHBOARD DTOs ========================

    /// <summary>
    /// Summary statistics for the dashboard.
    /// </summary>
    public class DashboardSummaryDto
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int NotStartedTasks { get; set; }
        public double CompletionRate { get; set; } // Percentage: (completed / total) * 100
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
    }

    /// <summary>
    /// Task statistics grouped by department.
    /// </summary>
    public class DepartmentStatsDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public double CompletionRate { get; set; }
        public int EmployeeCount { get; set; }
    }

    /// <summary>
    /// Recent activity feed item.
    /// </summary>
    public class ActivityDto
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }
    }

    // ======================== PERFORMANCE DTOs ========================

    /// <summary>
    /// Performance metrics for a single employee.
    /// </summary>
    public class PerformanceDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalAssigned { get; set; }
        public int Completed { get; set; }
        public int InProgress { get; set; }
        public int Overdue { get; set; }
        public int NotStarted { get; set; }
        public double CompletionRate { get; set; } // (completed / total) * 100
        public double OnTimeRate { get; set; } // (completed on time / completed) * 100
        public double AverageCompletionDays { get; set; } // Avg days from creation to completion
        public double PerformanceScore { get; set; } // Weighted score (0-100)
    }

    // ======================== AUTH DTOs (Phase 7 prep) ========================

    public class LoginDto
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string Username { get; set; } = string.Empty;
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
    }
}
