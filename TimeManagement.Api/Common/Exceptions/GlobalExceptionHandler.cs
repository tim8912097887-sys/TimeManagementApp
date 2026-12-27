using Microsoft.AspNetCore.Diagnostics;
using TimeManagement.Api.Common.Responses;

namespace TimeManagement.Api.Common.Exceptions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, errorCode, message) = exception switch
        {
            DomainException ex =>
                (ex.StatusCode, ex.ErrorCode, ex.Message),

            _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    ErrorCodes.InternalServerError,
                    "非預期伺服器錯誤"
                )
        };

        if (statusCode >= 500)
        {
            logger.LogError(
                exception,
                "Unhandled exception occurred. TraceId: {TraceId}",
                context.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Request failed. ErrorCode: {ErrorCode}, TraceId: {TraceId}",
                errorCode,
                context.TraceIdentifier);
        }

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(
            ApiResponse.Fail(errorCode, message),
            cancellationToken);

        return true;
    }
}