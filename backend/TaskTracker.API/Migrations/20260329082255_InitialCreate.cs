using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskTracker.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    DateOfJoining = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Employee"),
                    EmployeeId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AssignedToEmployeeId = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Employees_AssignedToEmployeeId",
                        column: x => x.AssignedToEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TaskStatusLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    OldStatus = table.Column<int>(type: "int", nullable: false),
                    NewStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStatusLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskStatusLogs_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskStatusLogs_Users_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Software development and infrastructure", "Engineering", null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Brand, content, and campaigns", "Marketing", null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Revenue and client relationships", "Sales", null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Customer support and success", "Support", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "EmployeeId", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "$2a$11$placeholder_hash_admin", "Admin", "admin" });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "DateOfJoining", "DepartmentId", "Email", "FirstName", "IsActive", "LastName", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "john.doe@company.com", "John", true, "Doe", null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "sara.khan@company.com", "Sara", true, "Khan", null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "bob.miller@company.com", "Bob", true, "Miller", null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2022, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "jane.smith@company.com", "Jane", true, "Smith", null },
                    { 5, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "alex.rivera@company.com", "Alex", true, "Rivera", null }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "DateOfJoining", "DepartmentId", "Email", "FirstName", "LastName", "UpdatedAt" },
                values: new object[] { 6, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "emily.chen@company.com", "Emily", "Chen", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Users are getting logged out after 5 minutes. Investigate token refresh logic.", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, "Fix login authentication timeout", null },
                    { 2, 2, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Document all new endpoints added in Q1.", new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, "Update API documentation", null },
                    { 3, 3, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Review the new dashboard design with the team.", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, "Design review for dashboard", null }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Title", "UpdatedAt" },
                values: new object[] { 4, 1, null, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, "Add xUnit tests covering all CRUD operations.", new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Write unit tests for TaskService", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 5, 4, null, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Apply the new schema changes for performance tracking.", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Database migration for new schema", null },
                    { 6, 2, new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), null, "Build a responsive landing page for the Q2 campaign.", new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, "Create marketing landing page", null },
                    { 7, 1, null, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), null, "Add indexes and rewrite slow queries for the performance dashboard.", new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1, "Optimize SQL queries for reports", null },
                    { 8, 3, new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Prepare slides and demo environment for client meeting.", new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, "Client demo preparation", null },
                    { 9, 4, new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), null, "Create global exception handler for consistent API error responses.", new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, "Implement error handling middleware", null },
                    { 10, 5, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Analyze Q1 customer feedback and create summary report.", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, "Customer feedback analysis", null }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Title", "UpdatedAt" },
                values: new object[] { 11, 1, null, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "Configure GitHub Actions for automated build and deployment.", new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Set up CI/CD pipeline", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Status", "Title", "UpdatedAt" },
                values: new object[] { 12, 2, null, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), null, "Plan content calendar for Q2 social media posts.", new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Social media content calendar", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Title", "UpdatedAt" },
                values: new object[] { 13, 3, null, new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), null, "Review and update sales pipeline for Q2 targets.", new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Sales pipeline review", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[] { 14, 4, null, new DateTime(2026, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), null, "Clean up the auth module code, add refresh token support.", new DateTime(2026, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "Refactor user authentication module", null });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "AssignedToEmployeeId", "CompletedAt", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Title", "UpdatedAt" },
                values: new object[] { 15, 5, null, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), null, "Write step-by-step onboarding guide for new support team members.", new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Create onboarding documentation", null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "EmployeeId", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "$2a$11$placeholder_hash_john", "Employee", "john.doe" },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "$2a$11$placeholder_hash_sara", "Employee", "sara.khan" }
                });

            migrationBuilder.InsertData(
                table: "TaskStatusLogs",
                columns: new[] { "Id", "ChangedAt", "ChangedByUserId", "NewStatus", "OldStatus", "TaskId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), 3, 1, 0, 2 },
                    { 2, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Utc), 3, 2, 1, 2 },
                    { 3, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Utc), 2, 1, 0, 1 },
                    { 4, new DateTime(2026, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), 3, 2, 1, 6 },
                    { 5, new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 8 },
                    { 6, new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), null, 2, 1, 9 }
                });

            migrationBuilder.CreateIndex(
                name: "UQ_Departments_Name",
                table: "Departments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_IsActive",
                table: "Employees",
                column: "IsActive",
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "UQ_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedTo_Status",
                table: "Tasks",
                columns: new[] { "AssignedToEmployeeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedToEmployeeId",
                table: "Tasks",
                column: "AssignedToEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedByUserId",
                table: "Tasks",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_DueDate",
                table: "Tasks",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Status",
                table: "Tasks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Status_DueDate",
                table: "Tasks",
                columns: new[] { "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatusLogs_ChangedByUserId",
                table: "TaskStatusLogs",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatusLogs_TaskId",
                table: "TaskStatusLogs",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_EmployeeId",
                table: "Users",
                column: "EmployeeId",
                unique: true,
                filter: "[EmployeeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskStatusLogs");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
