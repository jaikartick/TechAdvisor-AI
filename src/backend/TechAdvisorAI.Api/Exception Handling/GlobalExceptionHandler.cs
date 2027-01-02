using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            DomainException =>
                (StatusCodes.Status400BadRequest,
                 "Domain validation failed"),

            ValidationException =>
                (StatusCodes.Status400BadRequest,
                 "Validation failed"),

            NotFoundException =>
                (StatusCodes.Status404NotFound,
                 "Resource not found"),

            ConflictException =>
                (StatusCodes.Status409Conflict,
                 "Resource conflict"),
            
            AiServiceResponseException => 
                (StatusCodes.Status502BadGateway, 
                    "Invalid AI provider response"),
            
            AiServiceTimeoutException =>
                (StatusCodes.Status504GatewayTimeout,
                    "AI assistant timeout"),
            
            AiServiceUnavailableException => 
                (StatusCodes.Status503ServiceUnavailable,
                    "AI assistant unavailable"),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "Internal server error")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path}. TraceId: {TraceId}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Request failed with status {StatusCode}. " +
                "ExceptionType: {ExceptionType}. TraceId: {TraceId}",
                statusCode,
                exception.GetType().Name,
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,

            Detail = statusCode >= 500
                ? "An unexpected error occurred."
                : exception.Message,

            Instance = httpContext.Request.Path.Value,
            Extensions =
            {
                ["traceId"] = httpContext.TraceIdentifier
            }
        };

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });
    }
}