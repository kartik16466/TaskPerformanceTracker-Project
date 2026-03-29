// =============================================================================
// Priority.cs — Defines task priority levels
// =============================================================================
// 💡 WHY WE DO THIS: Enums give us type safety. Instead of passing magic
// numbers (0, 1, 2, 3) around, we use meaningful names. This prevents bugs
// like accidentally setting priority to 99, and makes code self-documenting.
//
// ⚠️ COMMON MISTAKE: Don't use strings for enums in the database ("High", "Low").
// Strings are slower to compare, take more space, and are prone to typos.
// Use integers in the DB, enums in code, and convert at the API layer.
// =============================================================================

namespace TaskTracker.API.Models.Enums
{
    /// <summary>
    /// Represents the priority level of a task.
    /// Stored as an integer (0-3) in the database.
    /// </summary>
    public enum Priority
    {
        Low = 0,       // Nice to do, no urgency
        Medium = 1,    // Normal work item
        High = 2,      // Important, needs attention soon
        Critical = 3   // Urgent — must be done ASAP
    }
}
