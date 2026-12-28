using System.Text.Json;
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

            BadHttpRequestException ex => ex.StatusCode switch
            {
                StatusCodes.Status415UnsupportedMediaType =>
                    (StatusCodes.Status415UnsupportedMediaType, ErrorCodes.UnsupportedMediaType, "不支援的 Content-Type"),
                StatusCodes.Status413PayloadTooLarge =>
                    (StatusCodes.Status413PayloadTooLarge, ErrorCodes.ValidationError, "請求內容過大"),
                _ =>
                    (ex.StatusCode, ErrorCodes.ValidationError, "請求格式錯誤")
            },

            JsonException =>
                (StatusCodes.Status400BadRequest, ErrorCodes.ValidationError, "JSON 格式錯誤"),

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