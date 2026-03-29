using TaskTracker.API.DTOs;
using TaskTracker.API.Models;

namespace TaskTracker.API.Repositories.Interfaces
{
    /// <summary>
    /// Contract for employee data operations.
    /// </summary>
    public interface IEmployeeRepository
    {
        Task<(IEnumerable<Employee> Items, int TotalCount)> GetAllAsync(QueryParameters parameters);
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(Employee employee);
        Task<Employee?> UpdateAsync(int id, Employee employee);
        Task<bool> SoftDeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
        Task<PerformanceDto> GetPerformanceAsync(int employeeId);
        Task<IEnumerable<PerformanceDto>> GetAllPerformanceAsync();
    }
}
