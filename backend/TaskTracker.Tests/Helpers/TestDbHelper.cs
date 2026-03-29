// TestDbHelper.cs — Clean InMemory database for testing (no seed data)
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Models;
using TaskTracker.API.Models.Enums;

namespace TaskTracker.Tests.Helpers;

public static class TestDbHelper
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);
        // Don't call EnsureCreated — it would apply HasData seed.
        // InMemory provider works without schema creation.
        return context;
    }

    public static AppDbContext CreateContextWithData()
    {
        var context = CreateContext();
        SeedTestData(context);
        return context;
    }

    private static void SeedTestData(AppDbContext context)
    {
        context.Departments.AddRange(
            new Department { Id = 100, Name = "Test Engineering", Description = "Test dept" },
            new Department { Id = 101, Name = "Test Marketing", Description = "Test dept 2" }
        );

        context.Employees.AddRange(
            new Employee { Id = 100, FirstName = "Alice", LastName = "Tester", Email = "alice@test.com", DepartmentId = 100, DateOfJoining = new DateTime(2023, 1, 1), IsActive = true },
            new Employee { Id = 101, FirstName = "Bob", LastName = "Checker", Email = "bob@test.com", DepartmentId = 101, DateOfJoining = new DateTime(2023, 6, 1), IsActive = true },
            new Employee { Id = 102, FirstName = "Inactive", LastName = "Employee", Email = "inactive@test.com", DepartmentId = 100, DateOfJoining = new DateTime(2022, 1, 1), IsActive = false }
        );

        context.Tasks.AddRange(
            new TaskItem { Id = 100, Title = "Completed Task", Description = "Done", Priority = Priority.High, Status = TaskItemStatus.Completed, DueDate = DateTime.UtcNow.AddDays(5), AssignedToEmployeeId = 100, CompletedAt = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Id = 101, Title = "In Progress Task", Description = "Working", Priority = Priority.Medium, Status = TaskItemStatus.InProgress, DueDate = DateTime.UtcNow.AddDays(10), AssignedToEmployeeId = 100 },
            new TaskItem { Id = 102, Title = "Overdue Task", Description = "Past due", Priority = Priority.Critical, Status = TaskItemStatus.Overdue, DueDate = DateTime.UtcNow.AddDays(-5), AssignedToEmployeeId = 101 },
            new TaskItem { Id = 103, Title = "Not Started Task", Description = "Pending", Priority = Priority.Low, Status = TaskItemStatus.NotStarted, DueDate = DateTime.UtcNow.AddDays(20), AssignedToEmployeeId = 101 },
            new TaskItem { Id = 104, Title = "Another Completed", Description = "Also done", Priority = Priority.Medium, Status = TaskItemStatus.Completed, DueDate = DateTime.UtcNow.AddDays(3), AssignedToEmployeeId = 100, CompletedAt = DateTime.UtcNow.AddDays(-2) }
        );

        context.SaveChanges();
    }
}
