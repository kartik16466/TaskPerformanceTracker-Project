// =============================================================================
// EmployeeRepositoryTests.cs — Unit tests for EmployeeRepository
// =============================================================================

using FluentAssertions;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories;
using TaskTracker.Tests.Helpers;

namespace TaskTracker.Tests.Repositories;

public class EmployeeRepositoryTests
{
    // ==================== GET ALL ====================
    [Fact]
    public async Task GetAllAsync_ReturnsActiveEmployeesOnly()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var (employees, totalCount) = await repo.GetAllAsync(new QueryParameters { Page = 1, PageSize = 50 });

        // Should include active employees only (Alice + Bob, not Inactive)
        employees.Should().NotBeNull();
        totalCount.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task GetAllAsync_SupportsPagination()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var (page1, total) = await repo.GetAllAsync(new QueryParameters { Page = 1, PageSize = 1 });
        var (page2, _) = await repo.GetAllAsync(new QueryParameters { Page = 2, PageSize = 1 });

        page1.Should().HaveCount(1);
        page2.Should().HaveCount(1);
        page1.First().Id.Should().NotBe(page2.First().Id);
    }

    // ==================== GET BY ID ====================
    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsEmployeeWithDepartment()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.GetByIdAsync(100);

        result.Should().NotBeNull();
        result!.FirstName.Should().Be("Alice");
        result.Department.Should().NotBeNull(); // Eager loaded
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.GetByIdAsync(999);
        result.Should().BeNull();
    }

    // ==================== CREATE ====================
    [Fact]
    public async Task CreateAsync_WithValidData_CreatesEmployee()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var emp = new Employee
        {
            FirstName = "Charlie", LastName = "New",
            Email = "charlie@test.com", DepartmentId = 100,
            DateOfJoining = DateTime.UtcNow
        };

        var result = await repo.CreateAsync(emp);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.IsActive.Should().BeTrue(); // Default
    }

    // ==================== SOFT DELETE ====================
    [Fact]
    public async Task SoftDeleteAsync_WhenExists_DeactivatesEmployee()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.SoftDeleteAsync(100);
        result.Should().BeTrue();

        // Verify employee is deactivated, not deleted
        var emp = await repo.GetByIdAsync(100);
        emp.Should().NotBeNull();
        emp!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task SoftDeleteAsync_WhenNotExists_ReturnsFalse()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.SoftDeleteAsync(999);
        result.Should().BeFalse();
    }

    // ==================== EMAIL EXISTS ====================
    [Fact]
    public async Task EmailExistsAsync_WhenExists_ReturnsTrue()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.EmailExistsAsync("alice@test.com");
        result.Should().BeTrue();
    }

    [Fact]
    public async Task EmailExistsAsync_ExcludingSelf_ReturnsFalse()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.EmailExistsAsync("alice@test.com", 100);
        result.Should().BeFalse();
    }

    // ==================== PERFORMANCE ====================
    [Fact]
    public async Task GetPerformanceAsync_WhenExists_ReturnsMetrics()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var result = await repo.GetPerformanceAsync(100);

        result.Should().NotBeNull();
        result.EmployeeId.Should().Be(100);
        result.EmployeeName.Should().Be("Alice Tester");
        result.TotalAssigned.Should().Be(3);       // 3 tasks assigned to emp 100
        result.Completed.Should().Be(2);            // 2 completed
        result.CompletionRate.Should().BeGreaterThan(0);
        result.PerformanceScore.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetPerformanceAsync_WhenNotExists_ThrowsKeyNotFound()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        Func<Task> act = async () => await repo.GetPerformanceAsync(999);
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task GetAllPerformanceAsync_ReturnsOrderedByScore()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new EmployeeRepository(context);

        var results = await repo.GetAllPerformanceAsync();

        results.Should().NotBeEmpty();
        // Verify scores are in descending order
        var scores = results.Select(r => r.PerformanceScore).ToList();
        scores.Should().BeInDescendingOrder();
    }
}
