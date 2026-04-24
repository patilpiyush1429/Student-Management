using StudentManagementSystem.Api.Models;
using StudentManagementSystem.Application.Common.Exceptions;

namespace StudentManagementSystem.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly IHostEnvironment _environment;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException exception)
        {
            _logger.LogWarning(exception, "Handled application exception for request {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, exception.StatusCode, exception.Message, exception.Details);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception for request {Method} {Path}", context.Request.Method, context.Request.Path);

            var details = _environment.IsDevelopment()
                ? exception.Message
                : "Refer to server logs for more information.";

            await HandleExceptionAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.", details);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, int statusCode, string message, string? details)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new ExceptionResponse
        {
            Message = message,
            StatusCode = statusCode,
            Details = details
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
