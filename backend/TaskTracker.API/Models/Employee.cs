// =============================================================================
// Employee.cs — Entity model for employees
// =============================================================================
// 💡 WHY WE DO THIS: The Employee entity is the core of this application.
// Employees are assigned tasks, and their performance is measured based on
// how well they complete those tasks.
//
// Notice we use "soft delete" (IsActive flag) instead of actually deleting
// employee records. This preserves historical data integrity — if you hard-
// delete an employee, all their task history becomes orphaned.
//
// ⚠️ COMMON MISTAKE: Hard-deleting records in business applications.
// In the real world, you almost never permanently delete data.
// Use soft deletes (IsActive = false) and filter them out in queries.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.API.Models
{
    /// <summary>
    /// Represents an employee who can be assigned tasks.
    /// Linked to a Department and optionally to a User account.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        // Foreign key to Department table
        // 💡 WHY we explicitly declare this: EF Core can infer FKs from navigation
        // properties, but being explicit makes the relationship crystal clear and
        // gives us direct access to the FK value without loading the related entity.
        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Date of joining is required.")]
        public DateTime DateOfJoining { get; set; }

        // Soft delete flag — false means "this employee has been deactivated"
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // ===================== NAVIGATION PROPERTIES =====================
        // These don't create columns in the database. They tell EF Core
        // about relationships so it can generate JOINs automatically.

        // Many-to-one: each employee belongs to one department
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // One-to-many: one employee can have many tasks assigned
        public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();

        // One-to-one (optional): an employee may or may not have a user account
        public User? User { get; set; }

        // ===================== COMPUTED PROPERTY =====================
        // [NotMapped] means this property does NOT become a database column.
        // It's computed on the fly when accessed in C# code.
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}
