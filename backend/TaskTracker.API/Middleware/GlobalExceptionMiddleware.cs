// =============================================================================
// GlobalExceptionMiddleware.cs — Catches ALL unhandled exceptions
// =============================================================================
// 💡 WHY WE DO THIS: Without this middleware, unhandled exceptions would:
//   1. Return ugly HTML error pages (not JSON)
//   2. Expose stack traces to clients (SECURITY RISK)
//   3. Crash specific requests without proper error logging
//
// This middleware wraps the ENTIRE request pipeline. If ANY code throws
// an unhandled exception, this catches it and returns a clean JSON response.
//
// ⚠️ COMMON MISTAKE: Wrapping every controller action in try-catch.
// That's repetitive and fragile. A global exception handler catches
// EVERYTHING in one place — DRY (Don't Repeat Yourself).
// =============================================================================

using System.Net;
using System.Text.Json;
using TaskTracker.API.DTOs;

namespace TaskTracker.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        // _next is the next middleware in the pipeline. We call it to continue
        // processing the request. If it throws, we catch it here.
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Called for every HTTP request. Wraps the pipeline in a try-catch.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass the request to the next middleware (eventually reaches a controller)
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the full exception (this goes to the console/file, NOT to the client)
                _logger.LogError(ex, "An unhandled exception occurred. Path: {Path}, Method: {Method}",
                    context.Request.Path, context.Request.Method);

                // Return a clean JSON error response to the client
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            // Map exception types to appropriate HTTP status codes
            var (statusCode, message) = exception switch
            {
                // KeyNotFoundException → 404 Not Found
                KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),

                // ArgumentException → 400 Bad Request
                ArgumentException => (HttpStatusCode.BadRequest, exception.Message),

                // UnauthorizedAccessException → 401 Unauthorized
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "You are not authorized to perform this action."),

                // InvalidOperationException → 409 Conflict
                InvalidOperationException => (HttpStatusCode.Conflict, exception.Message),

                // Everything else → 500 Internal Server Error
                // ⚠️ IMPORTANT: Never send the actual exception message in production!
                // It could contain sensitive information (connection strings, stack traces, etc.)
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
            };

            context.Response.StatusCode = (int)statusCode;

            var response = ApiResponse<object>.ErrorResponse(message);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(response, jsonOptions);
            await context.Response.WriteAsync(json);
        }
    }

    // Extension method to make middleware registration clean in Program.cs
    // Usage: app.UseGlobalExceptionHandling()
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
