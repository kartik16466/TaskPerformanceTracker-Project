// =============================================================================
// DepartmentRepositoryTests.cs — Unit tests for DepartmentRepository
// =============================================================================
// 💡 TEST NAMING CONVENTION: MethodName_Scenario_ExpectedResult
// Example: GetAllAsync_WhenDepartmentsExist_ReturnsDepartments
//
// WHY: Clear names tell you exactly what failed without reading the test body.
// =============================================================================

using FluentAssertions;
using TaskTracker.API.Models;
using TaskTracker.API.Repositories;
using TaskTracker.Tests.Helpers;

namespace TaskTracker.Tests.Repositories;

public class DepartmentRepositoryTests
{
    // ==================== GET ALL ====================
    [Fact]
    public async Task GetAllAsync_WhenDepartmentsExist_ReturnsDepartments()
    {
        // Arrange — set up test data
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        // Act — call the method we're testing
        var result = await repo.GetAllAsync();

        // Assert — verify the result
        result.Should().NotBeNull();
        result.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        using var context = TestDbHelper.CreateContext(); // Empty DB
        var repo = new DepartmentRepository(context);

        var result = await repo.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // ==================== GET BY ID ====================
    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDepartment()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var result = await repo.GetByIdAsync(100);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Engineering");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var result = await repo.GetByIdAsync(999);

        result.Should().BeNull();
    }

    // ==================== CREATE ====================
    [Fact]
    public async Task CreateAsync_WithValidData_CreatesDepartment()
    {
        using var context = TestDbHelper.CreateContext();
        var repo = new DepartmentRepository(context);

        var dept = new Department { Name = "New Dept", Description = "Created in test" };
        var result = await repo.CreateAsync(dept);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0); // Auto-generated ID
        result.Name.Should().Be("New Dept");

        // Verify it's actually in the database
        var fromDb = await repo.GetByIdAsync(result.Id);
        fromDb.Should().NotBeNull();
    }

    // ==================== UPDATE ====================
    [Fact]
    public async Task UpdateAsync_WhenExists_UpdatesDepartment()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var updated = new Department { Name = "Updated Engineering", Description = "Updated desc" };
        var result = await repo.UpdateAsync(100, updated);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Updated Engineering");
    }

    [Fact]
    public async Task UpdateAsync_WhenNotExists_ReturnsNull()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var updated = new Department { Name = "Ghost", Description = "Doesn't exist" };
        var result = await repo.UpdateAsync(999, updated);

        result.Should().BeNull();
    }

    // ==================== DELETE ====================
    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsTrue()
    {
        using var context = TestDbHelper.CreateContext();
        var repo = new DepartmentRepository(context);

        // Create a standalone department (no employees)
        var dept = new Department { Name = "To Delete", Description = "Will be removed" };
        var created = await repo.CreateAsync(dept);

        var result = await repo.DeleteAsync(created.Id);
        result.Should().BeTrue();

        // Verify it's gone
        var fromDb = await repo.GetByIdAsync(created.Id);
        fromDb.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_WhenNotExists_ReturnsFalse()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var result = await repo.DeleteAsync(999);
        result.Should().BeFalse();
    }

    // ==================== NAME EXISTS ====================
    [Fact]
    public async Task NameExistsAsync_WhenExists_ReturnsTrue()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var result = await repo.NameExistsAsync("Test Engineering");
        result.Should().BeTrue();
    }

    [Fact]
    public async Task NameExistsAsync_WhenNotExists_ReturnsFalse()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        var result = await repo.NameExistsAsync("Nonexistent Department");
        result.Should().BeFalse();
    }

    [Fact]
    public async Task NameExistsAsync_WithExcludeId_IgnoresSelf()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DepartmentRepository(context);

        // Check own name, excluding self — should return false
        var result = await repo.NameExistsAsync("Test Engineering", 100);
        result.Should().BeFalse();
    }
}
