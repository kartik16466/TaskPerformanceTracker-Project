// =============================================================================
// AppDbContext.cs — The "bridge" between C# and SQL Server
// =============================================================================
// 💡 WHY WE DO THIS: DbContext is EF Core's central class. It:
//   1. Manages the database connection
//   2. Maps C# classes to database tables (via DbSet<T> properties)
//   3. Tracks changes to objects and generates SQL for INSERT/UPDATE/DELETE
//   4. Applies database schema rules via Fluent API (OnModelCreating)
//
// Think of it as a session with the database — you ask it for data,
// make changes in memory, and then call SaveChanges() to send those
// changes to SQL Server as a transaction.
//
// ⚠️ COMMON MISTAKE: Making DbContext a Singleton. DbContext is NOT
// thread-safe. Always register it as Scoped (one per HTTP request).
// EF Core handles this automatically when you use AddDbContext<T>().
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Models;
using TaskTracker.API.Models.Enums;

namespace TaskTracker.API.Data
{
    /// <summary>
    /// Application database context — configures EF Core to work with SQL Server.
    /// </summary>
    public class AppDbContext : DbContext
    {
        // Constructor receives connection options from dependency injection
        // 💡 WHY: This lets us swap the database provider in tests (use InMemory)
        // without changing any code in this class.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ===================== DB SETS =====================
        // Each DbSet<T> creates a table in the database.
        // The property name becomes the default table name.
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<TaskStatusLog> TaskStatusLogs { get; set; }

        // ===================== FLUENT API CONFIGURATION =====================
        // 💡 WHY Fluent API over Data Annotations:
        // - Data Annotations (like [Required], [MaxLength]) are simpler for basic rules
        // - Fluent API is more powerful: composite keys, indexes, cascade rules, etc.
        // - Best practice: Use Data Annotations for simple stuff, Fluent API for complex stuff
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== DEPARTMENT CONFIGURATION ====================
            modelBuilder.Entity<Department>(entity =>
            {
                // Table name (explicit is better than implicit)
                entity.ToTable("Departments");

                // Unique constraint on department name — no two departments with same name
                entity.HasIndex(d => d.Name)
                    .IsUnique()
                    .HasDatabaseName("UQ_Departments_Name");

                // Default value for CreatedAt — SQL Server will set this automatically
                entity.Property(d => d.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });

            // ==================== EMPLOYEE CONFIGURATION ====================
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");

                // Unique email constraint — prevents duplicate employee emails
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("UQ_Employees_Email");

                // Index on DepartmentId — speeds up "get employees by department" queries
                entity.HasIndex(e => e.DepartmentId)
                    .HasDatabaseName("IX_Employees_DepartmentId");

                // Filtered index — only indexes active employees
                // 💡 WHY: Most queries only care about active employees.
                // A filtered index is smaller and faster because it skips inactive rows.
                entity.HasIndex(e => e.IsActive)
                    .HasDatabaseName("IX_Employees_IsActive")
                    .HasFilter("[IsActive] = 1");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // Relationship: Employee belongs to Department
                // OnDelete Restrict means: you can't delete a department that has employees
                // 💡 WHY Restrict not Cascade: Accidentally deleting a department
                // should NOT wipe out all its employees. That would be catastrophic.
                entity.HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ==================== TASK CONFIGURATION ====================
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("Tasks");

                // ===== INDEXES — This is where the ~30% optimization happens =====
                // These indexes are carefully designed for our most common query patterns.
                // Phase 3 will explain each one in detail with execution plans.

                // Index 1: Get all tasks for a specific employee
                // Used by: GET /api/tasks/employee/{employeeId}
                entity.HasIndex(t => t.AssignedToEmployeeId)
                    .HasDatabaseName("IX_Tasks_AssignedToEmployeeId");

                // Index 2: Filter tasks by status (the most common filter)
                // Used by: GET /api/tasks?status=InProgress
                entity.HasIndex(t => t.Status)
                    .HasDatabaseName("IX_Tasks_Status");

                // Index 3: Composite index for "overdue tasks sorted by due date"
                // Used by: GET /api/tasks/overdue, Dashboard overdue count
                // 💡 WHY COMPOSITE: SQL Server can use one index for both columns
                // instead of doing two separate lookups and merging results.
                entity.HasIndex(t => new { t.Status, t.DueDate })
                    .HasDatabaseName("IX_Tasks_Status_DueDate");

                // Index 4: Composite index for "tasks for employee X with status Y"
                // Used by: Performance calculations, filtered task lists
                // This is the MOST impactful index — it covers the most common query pattern.
                entity.HasIndex(t => new { t.AssignedToEmployeeId, t.Status })
                    .HasDatabaseName("IX_Tasks_AssignedTo_Status");

                // Index 5: Due date for date range queries
                entity.HasIndex(t => t.DueDate)
                    .HasDatabaseName("IX_Tasks_DueDate");

                entity.Property(t => t.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(t => t.Status)
                    .HasDefaultValue(TaskItemStatus.NotStarted);

                entity.Property(t => t.Priority)
                    .HasDefaultValue(Priority.Medium);

                // Relationship: Task is assigned to an Employee
                entity.HasOne(t => t.AssignedToEmployee)
                    .WithMany(e => e.AssignedTasks)
                    .HasForeignKey(t => t.AssignedToEmployeeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship: Task is created by a User (optional)
                entity.HasOne(t => t.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(t => t.CreatedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== USER CONFIGURATION ====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasIndex(u => u.Username)
                    .IsUnique()
                    .HasDatabaseName("UQ_Users_Username");

                entity.Property(u => u.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(u => u.Role)
                    .HasDefaultValue("Employee");

                // Relationship: User optionally linked to Employee (1-to-1)
                entity.HasOne(u => u.Employee)
                    .WithOne(e => e.User)
                    .HasForeignKey<User>(u => u.EmployeeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== TASK STATUS LOG CONFIGURATION ====================
            modelBuilder.Entity<TaskStatusLog>(entity =>
            {
                entity.ToTable("TaskStatusLogs");

                // Index for fast audit trail lookups per task
                entity.HasIndex(l => l.TaskId)
                    .HasDatabaseName("IX_TaskStatusLogs_TaskId");

                entity.Property(l => l.ChangedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(l => l.TaskItem)
                    .WithMany(t => t.StatusLogs)
                    .HasForeignKey(l => l.TaskId)
                    .OnDelete(DeleteBehavior.Cascade); // Delete logs when task is deleted

                entity.HasOne(l => l.ChangedByUser)
                    .WithMany()
                    .HasForeignKey(l => l.ChangedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ==================== SEED DATA ====================
            // 💡 WHY: Seed data gives you something to work with immediately
            // after creating the database. No need to manually insert test data.
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seeds initial data into the database for development/testing.
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Engineering", Description = "Software development and infrastructure", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Department { Id = 2, Name = "Marketing", Description = "Brand, content, and campaigns", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Department { Id = 3, Name = "Sales", Description = "Revenue and client relationships", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Department { Id = 4, Name = "Support", Description = "Customer support and success", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Seed Employees
            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FirstName = "John", LastName = "Doe", Email = "john.doe@company.com", DepartmentId = 1, DateOfJoining = new DateTime(2023, 3, 15), IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Employee { Id = 2, FirstName = "Sara", LastName = "Khan", Email = "sara.khan@company.com", DepartmentId = 2, DateOfJoining = new DateTime(2023, 6, 1), IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Employee { Id = 3, FirstName = "Bob", LastName = "Miller", Email = "bob.miller@company.com", DepartmentId = 3, DateOfJoining = new DateTime(2023, 1, 10), IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Employee { Id = 4, FirstName = "Jane", LastName = "Smith", Email = "jane.smith@company.com", DepartmentId = 1, DateOfJoining = new DateTime(2022, 11, 20), IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Employee { Id = 5, FirstName = "Alex", LastName = "Rivera", Email = "alex.rivera@company.com", DepartmentId = 4, DateOfJoining = new DateTime(2024, 2, 1), IsActive = true, CreatedAt = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Employee { Id = 6, FirstName = "Emily", LastName = "Chen", Email = "emily.chen@company.com", DepartmentId = 1, DateOfJoining = new DateTime(2023, 8, 15), IsActive = false, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Seed Tasks — a mix of statuses, priorities, and due dates
            var tasks = new List<TaskItem>
            {
                new TaskItem { Id = 1, Title = "Fix login authentication timeout", Description = "Users are getting logged out after 5 minutes. Investigate token refresh logic.", Priority = Priority.High, Status = TaskItemStatus.InProgress, DueDate = new DateTime(2026, 4, 5), AssignedToEmployeeId = 1, CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 2, Title = "Update API documentation", Description = "Document all new endpoints added in Q1.", Priority = Priority.Medium, Status = TaskItemStatus.Completed, DueDate = new DateTime(2026, 3, 22), AssignedToEmployeeId = 2, CompletedAt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 3, Title = "Design review for dashboard", Description = "Review the new dashboard design with the team.", Priority = Priority.High, Status = TaskItemStatus.Overdue, DueDate = new DateTime(2026, 3, 20), AssignedToEmployeeId = 3, CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 4, Title = "Write unit tests for TaskService", Description = "Add xUnit tests covering all CRUD operations.", Priority = Priority.Low, Status = TaskItemStatus.NotStarted, DueDate = new DateTime(2026, 4, 15), AssignedToEmployeeId = 1, CreatedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 5, Title = "Database migration for new schema", Description = "Apply the new schema changes for performance tracking.", Priority = Priority.Critical, Status = TaskItemStatus.InProgress, DueDate = new DateTime(2026, 3, 30), AssignedToEmployeeId = 4, CreatedAt = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 6, Title = "Create marketing landing page", Description = "Build a responsive landing page for the Q2 campaign.", Priority = Priority.High, Status = TaskItemStatus.Completed, DueDate = new DateTime(2026, 3, 25), AssignedToEmployeeId = 2, CompletedAt = new DateTime(2026, 3, 24, 0, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 7, Title = "Optimize SQL queries for reports", Description = "Add indexes and rewrite slow queries for the performance dashboard.", Priority = Priority.Critical, Status = TaskItemStatus.InProgress, DueDate = new DateTime(2026, 4, 1), AssignedToEmployeeId = 1, CreatedAt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 8, Title = "Client demo preparation", Description = "Prepare slides and demo environment for client meeting.", Priority = Priority.High, Status = TaskItemStatus.Completed, DueDate = new DateTime(2026, 3, 18), AssignedToEmployeeId = 3, CompletedAt = new DateTime(2026, 3, 17, 0, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 9, Title = "Implement error handling middleware", Description = "Create global exception handler for consistent API error responses.", Priority = Priority.Medium, Status = TaskItemStatus.Completed, DueDate = new DateTime(2026, 3, 28), AssignedToEmployeeId = 4, CompletedAt = new DateTime(2026, 3, 27, 0, 0, 0, DateTimeKind.Utc), CreatedAt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 10, Title = "Customer feedback analysis", Description = "Analyze Q1 customer feedback and create summary report.", Priority = Priority.Medium, Status = TaskItemStatus.Overdue, DueDate = new DateTime(2026, 3, 15), AssignedToEmployeeId = 5, CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 11, Title = "Set up CI/CD pipeline", Description = "Configure GitHub Actions for automated build and deployment.", Priority = Priority.High, Status = TaskItemStatus.NotStarted, DueDate = new DateTime(2026, 4, 10), AssignedToEmployeeId = 1, CreatedAt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 12, Title = "Social media content calendar", Description = "Plan content calendar for Q2 social media posts.", Priority = Priority.Low, Status = TaskItemStatus.InProgress, DueDate = new DateTime(2026, 4, 5), AssignedToEmployeeId = 2, CreatedAt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 13, Title = "Sales pipeline review", Description = "Review and update sales pipeline for Q2 targets.", Priority = Priority.High, Status = TaskItemStatus.NotStarted, DueDate = new DateTime(2026, 4, 8), AssignedToEmployeeId = 3, CreatedAt = new DateTime(2026, 3, 22, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 14, Title = "Refactor user authentication module", Description = "Clean up the auth module code, add refresh token support.", Priority = Priority.Medium, Status = TaskItemStatus.InProgress, DueDate = new DateTime(2026, 4, 12), AssignedToEmployeeId = 4, CreatedAt = new DateTime(2026, 3, 22, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 15, Title = "Create onboarding documentation", Description = "Write step-by-step onboarding guide for new support team members.", Priority = Priority.Low, Status = TaskItemStatus.NotStarted, DueDate = new DateTime(2026, 4, 20), AssignedToEmployeeId = 5, CreatedAt = new DateTime(2026, 3, 25, 0, 0, 0, DateTimeKind.Utc) }
            };
            modelBuilder.Entity<TaskItem>().HasData(tasks);

            // Seed Users (passwords will be hashed properly in Phase 7)
            // For now, these are placeholder hashes
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", PasswordHash = "$2a$11$placeholder_hash_admin", Role = "Admin", EmployeeId = null, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 2, Username = "john.doe", PasswordHash = "$2a$11$placeholder_hash_john", Role = "Employee", EmployeeId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 3, Username = "sara.khan", PasswordHash = "$2a$11$placeholder_hash_sara", Role = "Employee", EmployeeId = 2, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            // Seed some TaskStatusLogs for the completed/overdue tasks
            modelBuilder.Entity<TaskStatusLog>().HasData(
                new TaskStatusLog { Id = 1, TaskId = 2, OldStatus = TaskItemStatus.NotStarted, NewStatus = TaskItemStatus.InProgress, ChangedAt = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = 3 },
                new TaskStatusLog { Id = 2, TaskId = 2, OldStatus = TaskItemStatus.InProgress, NewStatus = TaskItemStatus.Completed, ChangedAt = new DateTime(2026, 3, 20, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = 3 },
                new TaskStatusLog { Id = 3, TaskId = 1, OldStatus = TaskItemStatus.NotStarted, NewStatus = TaskItemStatus.InProgress, ChangedAt = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = 2 },
                new TaskStatusLog { Id = 4, TaskId = 6, OldStatus = TaskItemStatus.InProgress, NewStatus = TaskItemStatus.Completed, ChangedAt = new DateTime(2026, 3, 24, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = 3 },
                new TaskStatusLog { Id = 5, TaskId = 8, OldStatus = TaskItemStatus.InProgress, NewStatus = TaskItemStatus.Completed, ChangedAt = new DateTime(2026, 3, 17, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = null },
                new TaskStatusLog { Id = 6, TaskId = 9, OldStatus = TaskItemStatus.InProgress, NewStatus = TaskItemStatus.Completed, ChangedAt = new DateTime(2026, 3, 27, 0, 0, 0, DateTimeKind.Utc), ChangedByUserId = null }
            );
        }
    }
}
