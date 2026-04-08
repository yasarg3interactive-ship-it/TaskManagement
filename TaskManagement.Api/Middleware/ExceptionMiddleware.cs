using System.Net;
using System.Text.Json;
using TaskManagement.Application.Exceptions;

namespace TaskManagement.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var statusCode = (int)HttpStatusCode.InternalServerError;
        var errorType = "Internal Server Error";

        switch (exception)
        {
            case NotFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                errorType = "Not Found";
                break;
            case UnauthorizedAccessException:
            case UnauthorizedException:
                statusCode = (int)HttpStatusCode.Unauthorized;
                errorType = "Unauthorized";
                break;
            case BadRequestException:
                statusCode = (int)HttpStatusCode.BadRequest;
                errorType = "Bad Request";
                break;
            case ConflictException:
                statusCode = (int)HttpStatusCode.Conflict;
                errorType = "Conflict";
                break;
        }

        context.Response.StatusCode = statusCode;

        var result = JsonSerializer.Serialize(new 
        { 
            error = exception.Message,
            type = errorType
        });
        
        return context.Response.WriteAsync(result);
    }
}
