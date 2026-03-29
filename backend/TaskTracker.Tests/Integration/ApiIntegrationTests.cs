// ApiIntegrationTests.cs — End-to-end API tests with InMemory database
using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.API.Data;
using TaskTracker.API.DTOs;

namespace TaskTracker.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.CustomFactory>
{
    private readonly HttpClient _client;

    public class CustomFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove ALL DbContext-related service registrations
                var descriptorsToRemove = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                             || d.ServiceType == typeof(AppDbContext)
                             || d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true)
                    .ToList();

                foreach (var d in descriptorsToRemove)
                    services.Remove(d);

                // Add InMemory database instead
                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase("IntegrationTestDb_" + Guid.NewGuid()));
            });

            builder.UseEnvironment("Development");
        }
    }

    public ApiIntegrationTests(CustomFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetDepartments_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/departments");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetDepartment_InvalidId_Returns404()
    {
        var response = await _client.GetAsync("/api/departments/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTasks_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tasks?page=1&pageSize=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetOverdueTasks_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tasks/overdue");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetDashboardSummary_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/dashboard/summary");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetDepartmentStats_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/dashboard/department-stats");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetRecentActivity_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/dashboard/recent-activity");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetEmployees_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/employees?page=1&pageSize=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetEmployeePerformance_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/employees/performance");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
