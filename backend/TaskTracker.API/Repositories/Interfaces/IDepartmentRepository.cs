// =============================================================================
// IDepartmentRepository.cs — Interface for department data access
// =============================================================================
// 💡 WHY INTERFACES: The Repository Pattern uses interfaces to:
//   1. DECOUPLE controllers from database logic — controllers don't know
//      if data comes from SQL Server, PostgreSQL, or a test mock
//   2. ENABLE TESTING — in unit tests, we create a FAKE implementation
//      that returns predefined data (no actual database needed)
//   3. FOLLOW SOLID PRINCIPLES — specifically Dependency Inversion:
//      "high-level modules should not depend on low-level modules"
//
// Think of an interface as a CONTRACT: "I promise I can do these things,
// but I won't tell you HOW I do them."
// =============================================================================

using TaskTracker.API.Models;

namespace TaskTracker.API.Repositories.Interfaces
{
    /// <summary>
    /// Contract for department data operations.
    /// </summary>
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task<Department> CreateAsync(Department department);
        Task<Department?> UpdateAsync(int id, Department department);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
    }
}
