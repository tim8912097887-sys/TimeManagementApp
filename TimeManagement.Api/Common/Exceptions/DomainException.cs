namespace TimeManagement.Api.Common.Exceptions;

public sealed class DomainException(int statusCode, string errorCode, string message) : Exception(message)
{

    public int StatusCode { get; } = statusCode;
    public string ErrorCode { get; } = errorCode;
}