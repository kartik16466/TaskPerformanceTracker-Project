// =============================================================================
// Department.cs — Entity model for company departments
// =============================================================================
// 💡 WHY WE DO THIS: Entity models represent database tables as C# classes.
// Entity Framework Core reads these classes and creates the corresponding
// tables in SQL Server. Each property becomes a column.
//
// This is called "Code-First" approach — you write C# classes first,
// and EF Core generates the database schema from them.
// =============================================================================

using System.ComponentModel.DataAnnotations;

namespace TaskTracker.API.Models
{
    /// <summary>
    /// Represents a company department (e.g., "Engineering", "Marketing").
    /// Each employee belongs to exactly one department.
    /// </summary>
    public class Department
    {
        // Primary Key — EF Core auto-detects properties named "Id" as PKs
        // The database will auto-generate this value (Identity column)
        public int Id { get; set; }

        // [Required] tells EF Core this column is NOT NULL
        // [MaxLength] sets nvarchar(100) instead of nvarchar(max) — important for indexing
        // ⚠️ COMMON MISTAKE: Not setting MaxLength. nvarchar(max) columns CANNOT be indexed
        // in SQL Server, which kills query performance on large tables.
        [Required(ErrorMessage = "Department name is required.")]
        [MaxLength(100, ErrorMessage = "Department name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        // Audit fields — track when records are created/modified
        // 💡 WHY: These are essential for debugging production issues.
        // "When was this record created?" is a question you'll ask often.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property — one department has many employees
        // 💡 WHY: This lets EF Core understand the relationship and
        // generate proper foreign key constraints in the database.
        // ICollection<Employee> means "this department can have 0 or more employees"
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
