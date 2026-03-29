// =============================================================================
// Program.cs — Application entry point and dependency injection setup
// =============================================================================
// 💡 WHY THIS FILE IS IMPORTANT: This is where you "wire up" the application.
// Every service, middleware, and configuration is registered here.
// If something isn't working, Program.cs is usually the first place to check.
//
// The file has two sections:
// 1. SERVICE REGISTRATION (builder.Services) — what your app CAN use
// 2. MIDDLEWARE PIPELINE (app.UseXxx) — HOW requests are processed
//
// ⚠️ COMMON MISTAKE: Middleware order matters! For example:
//   app.UseAuthentication() MUST come before app.UseAuthorization()
//   CORS MUST come before controllers
//   Exception handling should be FIRST (to catch errors from all other middleware)
// =============================================================================

using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Data;
using TaskTracker.API.Middleware;
using TaskTracker.API.Repositories;
using TaskTracker.API.Repositories.Interfaces;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==================== SERVICE REGISTRATION ====================
// Services are registered in the DI (Dependency Injection) container.
// When a controller needs an ITaskRepository, ASP.NET Core automatically
// creates a TaskRepository and passes it to the constructor.

// -- Database Context --
// AddDbContext registers AppDbContext as a SCOPED service (one per HTTP request)
// It reads the connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            // Retry on transient failures (network blips, deadlocks)
            // 💡 WHY: SQL Server can temporarily refuse connections under load.
            // This automatic retry prevents those from becoming user-visible errors.
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorNumbersToAdd: null);
        }));

// -- Repositories --
// AddScoped = new instance per HTTP request (matches DbContext lifetime)
// 💡 WHY Scoped not Singleton: Repositories use DbContext, which is Scoped.
// A Singleton repository would hold onto a dead DbContext after the first request.
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();

// -- AutoMapper --
// Scans the assembly for Profile classes (our MappingProfile.cs)
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// -- Controllers --
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings in JSON (e.g., "High" instead of 2)
        // 💡 WHY: The frontend can display "High" directly without mapping numbers
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

        // Use camelCase for JSON property names (C# PascalCase → JavaScript camelCase)
        // This is already the default, but being explicit is better
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;

        // Ignore null values to reduce response size
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// -- CORS (Cross-Origin Resource Sharing) --
// 💡 WHY: Browsers block requests from one origin (localhost:5173) to another
// (localhost:5001) by default. This is a security feature called "Same-Origin Policy".
// CORS explicitly allows our React frontend to call our API.
//
// ⚠️ COMMON MISTAKE: Using AllowAnyOrigin() in production. This allows ANY website
// to call your API. Always specify exact origins in production.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        var origins = builder.Configuration.GetSection("CorsOrigins").Get<string[]>();
        if (origins != null && origins.Length > 0)
        {
            policy.WithOrigins(origins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials(); // Needed for SignalR WebSockets
        }
        else
        {
            // Fallback for development
            policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

// -- Swagger / OpenAPI (API documentation) --
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==================== MIDDLEWARE PIPELINE ====================
// Middleware runs in ORDER. Each middleware can:
// 1. Process the request and pass it to the next middleware
// 2. Short-circuit the pipeline (stop processing)
// 3. Process the response on its way back

// ERROR HANDLING — must be FIRST to catch errors from all other middleware
app.UseGlobalExceptionHandling();

// Swagger (API documentation) — only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Tracker API v1");
        // Access Swagger at the root URL in development
        options.RoutePrefix = string.Empty;
    });
}

// HTTPS redirection — redirects HTTP to HTTPS
app.UseHttpsRedirection();

// CORS — must be before auth and controllers
app.UseCors("AllowReactApp");

// Authentication & Authorization (Phase 7 — currently no-op)
// app.UseAuthentication();
app.UseAuthorization();

// Controllers — maps HTTP routes to controller actions
app.MapControllers();

// ==================== DATABASE INITIALIZATION ====================
// Automatically apply pending migrations on startup (development only)
// 💡 WHY: In development, this saves you from running "dotnet ef database update"
// every time you change the schema. In production, you'd apply migrations manually.
//
// ⚠️ COMMON MISTAKE: Auto-migrating in production. This can cause data loss
// if a migration drops a column. Always review migrations before applying in production.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
        Console.WriteLine("✅ Database migrated successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Database migration failed: {ex.Message}");
        Console.WriteLine("Attempting to ensure database is created...");
        db.Database.EnsureCreated();
        Console.WriteLine("✅ Database created (without migrations).");
    }
}

Console.WriteLine("🚀 Task & Performance Tracker API is running!");
Console.WriteLine("📖 Swagger UI: https://localhost:5001");

app.Run();

// This line is needed for integration tests (WebApplicationFactory)
// It makes Program.cs a partial class that test projects can reference
public partial class Program { }
