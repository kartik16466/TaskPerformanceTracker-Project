// =============================================================================
// User.cs — Entity model for authentication users
// =============================================================================
// 💡 WHY SEPARATE FROM EMPLOYEE: Not every employee needs a login account,
// and the User table stores authentication-specific data (password hashes)
// that doesn't belong in the Employee table.
//
// This follows the principle of "Separation of Concerns" — the Employee
// table is about HR data, the User table is about security data.
//
// ⚠️ COMMON MISTAKE: Storing passwords as plain text. NEVER do this.
// Always store a ONE-WAY HASH (BCrypt, Argon2, or PBKDF2). You cannot
// reverse a hash to get the original password — that's the point.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.API.Models
{
    /// <summary>
    /// Represents a user who can log in to the system.
    /// Optionally linked to an Employee record.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        public string Username { get; set; } = string.Empty;

        // This stores the BCrypt hash, not the actual password
        // BCrypt hashes are typically ~60 characters, but we use 256 for safety
        [Required(ErrorMessage = "Password is required.")]
        [MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        // Role determines what the user can access (Admin vs Employee)
        // 💡 WHY string not enum: For simple 2-role systems, a string is fine.
        // For complex systems with many roles, you'd create a separate Roles table.
        [Required(ErrorMessage = "Role is required.")]
        [MaxLength(20)]
        public string Role { get; set; } = "Employee";

        // Optional link to Employee — an Admin might not be an employee
        public int? EmployeeId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ===================== NAVIGATION PROPERTIES =====================

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
