// =============================================================================
// TaskRepositoryTests.cs — Unit tests for TaskRepository
// =============================================================================

using FluentAssertions;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;
using TaskTracker.API.Models.Enums;
using TaskTracker.API.Repositories;
using TaskTracker.Tests.Helpers;

namespace TaskTracker.Tests.Repositories;

public class TaskRepositoryTests
{
    // ==================== GET ALL WITH FILTERS ====================
    [Fact]
    public async Task GetAllAsync_WithNoFilters_ReturnsAllTasks()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (tasks, totalCount) = await repo.GetAllAsync(new TaskQueryParameters { Page = 1, PageSize = 50 });

        tasks.Should().NotBeEmpty();
        totalCount.Should().Be(5); // 5 test tasks
    }

    [Fact]
    public async Task GetAllAsync_FilterByStatus_ReturnsFiltered()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (tasks, count) = await repo.GetAllAsync(new TaskQueryParameters
        {
            Status = TaskItemStatus.Completed, Page = 1, PageSize = 50
        });

        tasks.Should().NotBeEmpty();
        tasks.Should().OnlyContain(t => t.Status == TaskItemStatus.Completed);
        count.Should().Be(2); // 2 completed tasks
    }

    [Fact]
    public async Task GetAllAsync_FilterByPriority_ReturnsFiltered()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (tasks, count) = await repo.GetAllAsync(new TaskQueryParameters
        {
            Priority = Priority.Critical, Page = 1, PageSize = 50
        });

        tasks.Should().NotBeEmpty();
        tasks.Should().OnlyContain(t => t.Priority == Priority.Critical);
    }

    [Fact]
    public async Task GetAllAsync_FilterByEmployee_ReturnsFiltered()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (tasks, count) = await repo.GetAllAsync(new TaskQueryParameters
        {
            EmployeeId = 100, Page = 1, PageSize = 50
        });

        tasks.Should().NotBeEmpty();
        tasks.Should().OnlyContain(t => t.AssignedToEmployeeId == 100);
        count.Should().Be(3); // Alice has 3 tasks
    }

    [Fact]
    public async Task GetAllAsync_SearchByTitle_ReturnsMatches()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (tasks, count) = await repo.GetAllAsync(new TaskQueryParameters
        {
            Search = "Overdue", Page = 1, PageSize = 50
        });

        tasks.Should().NotBeEmpty();
        count.Should().Be(1);
        tasks.First().Title.Should().Contain("Overdue");
    }

    [Fact]
    public async Task GetAllAsync_Pagination_ReturnsCorrectPage()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var (page1, total) = await repo.GetAllAsync(new TaskQueryParameters { Page = 1, PageSize = 2 });
        var (page2, _) = await repo.GetAllAsync(new TaskQueryParameters { Page = 2, PageSize = 2 });

        page1.Should().HaveCount(2);
        page2.Should().HaveCount(2);
        total.Should().Be(5);
    }

    // ==================== GET BY ID ====================
    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsTaskWithEmployee()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.GetByIdAsync(100);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Completed Task");
        result.AssignedToEmployee.Should().NotBeNull(); // Eager loaded
    }

    // ==================== CREATE ====================
    [Fact]
    public async Task CreateAsync_WithValidData_CreatesTask()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var task = new TaskItem
        {
            Title = "Brand New Task",
            Description = "Created in test",
            Priority = Priority.High,
            Status = TaskItemStatus.NotStarted,
            DueDate = DateTime.UtcNow.AddDays(7),
            AssignedToEmployeeId = 100
        };

        var result = await repo.CreateAsync(task);

        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Title.Should().Be("Brand New Task");
    }

    // ==================== UPDATE STATUS ====================
    [Fact]
    public async Task UpdateStatusAsync_WhenExists_UpdatesStatus()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.UpdateStatusAsync(101, TaskItemStatus.Completed);

        result.Should().NotBeNull();
        result!.Status.Should().Be(TaskItemStatus.Completed);
        result.CompletedAt.Should().NotBeNull(); // Should set completion time
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenNotExists_ReturnsNull()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.UpdateStatusAsync(999, TaskItemStatus.Completed);
        result.Should().BeNull();
    }

    // ==================== OVERDUE TASKS ====================
    [Fact]
    public async Task GetOverdueTasksAsync_ReturnsOnlyOverdue()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.GetOverdueTasksAsync();

        result.Should().NotBeEmpty();
        result.Should().OnlyContain(t => t.Status == TaskItemStatus.Overdue);
    }

    // ==================== GET BY EMPLOYEE ====================
    [Fact]
    public async Task GetByEmployeeIdAsync_ReturnsEmployeeTasks()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.GetByEmployeeIdAsync(100);

        result.Should().NotBeEmpty();
        result.Should().HaveCount(3); // Alice has 3 tasks
        result.Should().OnlyContain(t => t.AssignedToEmployeeId == 100);
    }

    // ==================== DELETE ====================
    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsTrue()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new TaskRepository(context);

        var result = await repo.DeleteAsync(100);
        result.Should().BeTrue();

        // Verify it's gone
        var fromDb = await repo.GetByIdAsync(100);
        fromDb.Should().BeNull();
    }
}
