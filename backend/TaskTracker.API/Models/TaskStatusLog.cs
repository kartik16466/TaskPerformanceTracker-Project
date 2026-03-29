// =============================================================================
// TaskStatusLog.cs — Audit trail for task status changes
// =============================================================================
// 💡 WHY WE DO THIS: Audit trails are critical in business applications.
// When a manager asks "Who changed this task to Completed and when?",
// you need to have that data. This table records EVERY status change.
//
// This is part of NFR-14 from our requirements — a "Nice to Have" that
// separates professional applications from toy projects.
//
// In interviews, mentioning "audit logging" shows you think about
// data integrity and accountability — very impressive to interviewers.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskTracker.API.Models.Enums;

namespace TaskTracker.API.Models
{
    /// <summary>
    /// Records each status change for a task (audit trail).
    /// Example: Task #42 changed from "InProgress" to "Completed" by User #3 at 2024-03-15 14:30.
    /// </summary>
    public class TaskStatusLog
    {
        public int Id { get; set; }

        // Which task changed?
        [Required]
        public int TaskId { get; set; }

        // What was the status before the change?
        [Required]
        public TaskItemStatus OldStatus { get; set; }

        // What is the status after the change?
        [Required]
        public TaskItemStatus NewStatus { get; set; }

        // When did the change happen?
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        // Who made the change? (nullable for system-generated changes like auto-overdue)
        public int? ChangedByUserId { get; set; }

        // ===================== NAVIGATION PROPERTIES =====================

        [ForeignKey("TaskId")]
        public TaskItem? TaskItem { get; set; }

        [ForeignKey("ChangedByUserId")]
        public User? ChangedByUser { get; set; }
    }
}
