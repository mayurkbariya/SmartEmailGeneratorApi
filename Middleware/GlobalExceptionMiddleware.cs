using System.Net;
using System.Text.Json;

namespace SmartEmailGeneratorApi.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        string response;
        int statusCode;

        if (exception is ArgumentException or UnauthorizedAccessException)
        {
            statusCode = 400;
            response = JsonSerializer.Serialize(new { success = false, message = exception.Message, data = (object?)null }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        }
        else if (exception is Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            statusCode = 500;
            response = JsonSerializer.Serialize(new { success = false, message = "Database operation failed", data = (object?)null }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        }
        else if (exception is InvalidOperationException)
        {
            statusCode = 500;
            // Show actual error message (Groq API errors come as InvalidOperationException)
            response = JsonSerializer.Serialize(new { success = false, message = exception.Message, data = (object?)null }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        }
        else
        {
            statusCode = 500;
            response = JsonSerializer.Serialize(new { success = false, message = "Internal server error", data = (object?)null }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        }

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsync(response);
    }
}
