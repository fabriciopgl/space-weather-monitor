using SpaceMonitor.Application.Common.Exceptions;
using System.Net;
using System.Text.Json;

namespace SpaceMonitor.WebApi.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();

        var (statusCode, title, detail, errors) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "Validation Error",
                "One or more validation errors occurred.",
                validationEx.Errors
            ),
            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                "Not Found",
                notFoundEx.Message,
                null as IDictionary<string, string[]>
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Unauthorized",
                "You are not authorized to access this resource.",
                null
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "Server Error",
                "An unexpected error occurred.",
                null
            )
        };

        logger.LogError(exception, "Request failed: {Title} - {Detail}. CorrelationId: {CorrelationId}", title, detail, correlationId);

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new
        {
            type = $"https://httpstatuses.com/{(int)statusCode}",
            title,
            status = (int)statusCode,
            detail,
            instance = context.Request.Path.Value,
            correlationId,
            errors
        };

        var json = JsonSerializer.Serialize(problemDetails, _serializerOptions);

        await context.Response.WriteAsync(json);
    }
}
