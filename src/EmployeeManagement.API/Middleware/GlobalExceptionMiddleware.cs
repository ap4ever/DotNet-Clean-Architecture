using System.Net.Mime;
using EmployeeManagement.Application.Exceptions;
using EmployeeManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            DomainException domainEx => (
                StatusCodes.Status400BadRequest,
                "Business rule violation",
                domainEx.Message),

            NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Resource not found",
                notFoundEx.Message),

            DuplicateEmailException conflictEx => (
                StatusCodes.Status409Conflict,
                "Conflict",
                conflictEx.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                _environment.IsDevelopment()
                    ? exception.Message
                    : "An internal server error occurred. Please try again later.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception occurred while processing {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Handled {ExceptionType} with status {StatusCode} at {Path}",
                exception.GetType().Name,
                statusCode,
                context.Request.Path);
        }

        if (context.Response.HasStarted)
        {
            return;
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = MediaTypeNames.Application.ProblemJson;
        await context.Response.WriteAsJsonAsync(problemDetails, context.RequestAborted);
    }
}
