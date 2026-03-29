// =============================================================================
// TaskItem.cs — Entity model for tasks
// =============================================================================
// 💡 WHY WE NAME IT "TaskItem": C# already has a "Task" class in
// System.Threading.Tasks (used for async programming). If we named our
// entity "Task", every file would need: using Task = TaskTracker.API.Models.Task;
// That's messy. "TaskItem" avoids the collision entirely.
//
// This is the most important table — it stores all task data and is the
// primary target for our SQL optimization work in Phase 3. Most queries
// filter/sort by Status, Priority, DueDate, and AssignedToEmployeeId.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskTracker.API.Models.Enums;

namespace TaskTracker.API.Models
{
    /// <summary>
    /// Represents a task that can be assigned to an employee.
    /// Tracks the full lifecycle from creation to completion.
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Task title is required.")]
        [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string? Description { get; set; }

        // Enum stored as int in the database (0=Low, 1=Medium, 2=High, 3=Critical)
        // 💡 WHY int not string: Integer comparisons are faster than string comparisons.
        // An index on an int column is smaller and faster to traverse.
        [Required(ErrorMessage = "Priority is required.")]
        public Priority Priority { get; set; } = Priority.Medium;

        [Required(ErrorMessage = "Status is required.")]
        public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;

        [Required(ErrorMessage = "Due date is required.")]
        public DateTime DueDate { get; set; }

        // Foreign key — which employee is this task assigned to?
        [Required(ErrorMessage = "Task must be assigned to an employee.")]
        public int AssignedToEmployeeId { get; set; }

        // Foreign key — who created this task? (nullable for seeded data)
        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Set when Status changes to "Completed" — used to calculate performance metrics
        // 💡 WHY: We need to know WHEN a task was completed, not just IF it was completed.
        // CompletedAt vs DueDate tells us if it was on time or late.
        public DateTime? CompletedAt { get; set; }

        // ===================== NAVIGATION PROPERTIES =====================

        [ForeignKey("AssignedToEmployeeId")]
        public Employee? AssignedToEmployee { get; set; }

        [ForeignKey("CreatedByUserId")]
        public User? CreatedByUser { get; set; }

        // One task can have many status change logs (audit trail)
        public ICollection<TaskStatusLog> StatusLogs { get; set; } = new List<TaskStatusLog>();
    }
}
