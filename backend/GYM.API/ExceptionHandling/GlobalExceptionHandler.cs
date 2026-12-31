using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GYM.API.ExceptionHandling;

internal sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = httpContext.TraceIdentifier;
        var method = httpContext.Request.Method;
        var path = httpContext.Request.Path.Value ?? string.Empty;
        var exceptionType = exception.GetType().FullName ?? exception.GetType().Name;
        var innerExceptionType = exception.InnerException?.GetType().FullName;
        var isRequestAborted = httpContext.RequestAborted.IsCancellationRequested;

        if (exception is OperationCanceledException && isRequestAborted)
        {
            logger.LogWarning(
                exception,
                "Request aborted by client. TraceId={TraceId} Method={RequestMethod} Path={RequestPath} ExceptionType={ExceptionType} IsRequestAborted={IsRequestAborted}",
                traceId,
                method,
                path,
                exceptionType,
                isRequestAborted);
        }
        else
        {
            logger.LogError(
                exception,
                "Unhandled exception while processing request. TraceId={TraceId} Method={RequestMethod} Path={RequestPath} ExceptionType={ExceptionType} InnerExceptionType={InnerExceptionType} IsRequestAborted={IsRequestAborted}",
                traceId,
                method,
                path,
                exceptionType,
                innerExceptionType ?? "none",
                isRequestAborted);
        }

        if (httpContext.Response.HasStarted)
            return false;

        var statusCode = exception is OperationCanceledException && isRequestAborted
            ? StatusCodes.Status499ClientClosedRequest
            : StatusCodes.Status500InternalServerError;

        httpContext.Response.StatusCode = statusCode;

        if (statusCode == StatusCodes.Status499ClientClosedRequest)
            return true;

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Extensions =
            {
                ["traceId"] = traceId
            }
        };

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
