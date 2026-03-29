// =============================================================================
// DashboardRepositoryTests.cs — Unit tests for DashboardRepository
// =============================================================================

using FluentAssertions;
using TaskTracker.API.Repositories;
using TaskTracker.Tests.Helpers;

namespace TaskTracker.Tests.Repositories;

public class DashboardRepositoryTests
{
    [Fact]
    public async Task GetSummaryAsync_ReturnsCorrectCounts()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DashboardRepository(context);

        var summary = await repo.GetSummaryAsync();

        summary.Should().NotBeNull();
        summary.TotalTasks.Should().Be(5);
        summary.CompletedTasks.Should().Be(2);
        summary.InProgressTasks.Should().Be(1);
        summary.OverdueTasks.Should().Be(1);
        summary.NotStartedTasks.Should().Be(1);
        // 2 completed out of 5 = 40%
        summary.CompletionRate.Should().BeInRange(39.9, 40.1);
    }

    [Fact]
    public async Task GetSummaryAsync_WithNoTasks_ReturnsZeros()
    {
        using var context = TestDbHelper.CreateContext(); // Empty DB
        var repo = new DashboardRepository(context);

        var summary = await repo.GetSummaryAsync();

        summary.TotalTasks.Should().Be(0);
        summary.CompletionRate.Should().Be(0);
    }

    [Fact]
    public async Task GetDepartmentStatsAsync_ReturnsStatsPerDepartment()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DashboardRepository(context);

        var stats = await repo.GetDepartmentStatsAsync();

        stats.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetSummaryAsync_CountsEmployeesCorrectly()
    {
        using var context = TestDbHelper.CreateContextWithData();
        var repo = new DashboardRepository(context);

        var summary = await repo.GetSummaryAsync();

        // 3 total employees (Alice, Bob, Inactive)
        summary.TotalEmployees.Should().Be(3);
        // 2 active employees
        summary.ActiveEmployees.Should().Be(2);
    }
}
