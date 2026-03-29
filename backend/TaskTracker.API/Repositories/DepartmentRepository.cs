// =============================================================================
// DepartmentRepository.cs — Implementation of IDepartmentRepository
// =============================================================================
// 💡 WHY WE DO THIS: This class contains the ACTUAL database logic.
// The controller calls methods on this class through the interface,
// never knowing (or caring) about EF Core, LINQ, or SQL Server.
//
// All methods are ASYNC (return Task<T>) because database calls are I/O-bound.
// Using async prevents your API from blocking threads while waiting for SQL Server.
//
// ⚠️ COMMON MISTAKE: Not using async for DB calls. Synchronous DB calls block
// threads, which limits how many requests your API can handle concurrently.
// With async, a thread is freed while waiting for SQL Server to respond,
// allowing it to serve other requests.
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories.Interfaces;

namespace TaskTracker.API.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        // _context is our "gateway" to the database
        // 💡 WHY readonly: Once set in the constructor, it should never change.
        // This prevents accidental reassignment bugs.
        private readonly AppDbContext _context;

        // Constructor injection — ASP.NET Core's DI container provides the DbContext
        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all departments with their employee counts.
        /// </summary>
        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            // .Include(d => d.Employees) performs a SQL JOIN to load related employees
            // This is called "Eager Loading" — load related data in ONE query
            // Without Include, department.Employees would be null (Lazy Loading is off by default)
            return await _context.Departments
                .Include(d => d.Employees.Where(e => e.IsActive)) // Only include active employees
                .OrderBy(d => d.Name)
                .AsNoTracking() // 💡 Read-only query — skip change tracking for better performance
                .ToListAsync();
        }

        /// <summary>
        /// Gets a single department by ID.
        /// Returns null if not found (the controller will return 404).
        /// </summary>
        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.Employees.Where(e => e.IsActive))
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        /// <summary>
        /// Creates a new department.
        /// </summary>
        public async Task<Department> CreateAsync(Department department)
        {
            department.CreatedAt = DateTime.UtcNow;

            // .Add() marks the entity as "Added" in EF Core's change tracker
            _context.Departments.Add(department);

            // SaveChangesAsync() generates and executes the INSERT SQL statement
            // It also updates department.Id with the auto-generated value
            await _context.SaveChangesAsync();

            return department;
        }

        /// <summary>
        /// Updates an existing department.
        /// Returns null if the department doesn't exist.
        /// </summary>
        public async Task<Department?> UpdateAsync(int id, Department department)
        {
            // First, find the existing record
            var existing = await _context.Departments.FindAsync(id);
            if (existing == null) return null;

            // Update only the fields we allow to be changed
            existing.Name = department.Name;
            existing.Description = department.Description;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Deletes a department. Will fail if employees are assigned to it.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return false;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            // .AnyAsync() generates: SELECT CASE WHEN EXISTS(SELECT 1 FROM Departments WHERE Id = @id) ...
            // More efficient than loading the entire entity just to check existence
            return await _context.Departments.AnyAsync(d => d.Id == id);
        }

        /// <summary>
        /// Checks if a department name already exists (for unique constraint validation).
        /// excludeId skips a specific department (used during updates).
        /// </summary>
        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Departments
                .AnyAsync(d => d.Name.ToLower() == name.ToLower() && (!excludeId.HasValue || d.Id != excludeId.Value));
        }
    }
}
