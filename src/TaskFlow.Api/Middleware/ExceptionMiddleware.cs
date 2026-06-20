using System.Net;
using System.Text.Json;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Exceptions;

namespace TaskFlow.Api.Middleware;

public sealed class ExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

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
        catch (AppException appException)
        {
            if (appException.StatusCode >= 500)
            {
                _logger.LogError(appException, "Application error while processing {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }
            else
            {
                _logger.LogWarning(appException, "Application error while processing {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            }

            await WriteErrorResponseAsync(context, appException);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteErrorResponseAsync(
                context,
                new ApiErrorResponse
                {
                    Message = "Something went wrong",
                    Errors = []
                },
                (int)HttpStatusCode.InternalServerError);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, AppException appException)
    {
        await WriteErrorResponseAsync(
            context,
            new ApiErrorResponse
            {
                Message = appException.Message,
                Errors = appException.Errors.ToList()
            },
            appException.StatusCode);
    }

    private static async Task WriteErrorResponseAsync(
        HttpContext context,
        ApiErrorResponse errorResponse,
        int statusCode)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse, JsonOptions));
    }
}
