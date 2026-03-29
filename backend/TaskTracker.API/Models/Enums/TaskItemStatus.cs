// =============================================================================
// TaskItemStatus.cs — Defines task lifecycle statuses
// =============================================================================
// 💡 WHY WE DO THIS: A task flows through a defined lifecycle:
//    NotStarted → InProgress → Completed
//                           → Overdue (if past due date and not completed)
//
// We name this "TaskItemStatus" instead of "TaskStatus" because
// System.Threading.Tasks already has a "TaskStatus" enum in .NET,
// and that naming collision would cause confusing compiler errors.
//
// ⚠️ COMMON MISTAKE: Adding too many statuses. Keep it simple.
// If you need substates, use separate fields (e.g., "IsBlocked" bool).
// =============================================================================

namespace TaskTracker.API.Models.Enums
{
    /// <summary>
    /// Represents the current status of a task in its lifecycle.
    /// Stored as an integer (0-3) in the database.
    /// </summary>
    public enum TaskItemStatus
    {
        NotStarted = 0,   // Task created but work hasn't begun
        InProgress = 1,   // Someone is actively working on this
        Completed = 2,    // Task finished successfully
        Overdue = 3       // Past due date and not completed
    }
}
