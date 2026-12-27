namespace TimeManagement.Api.Common.Responses;

public sealed class ApiSuccessResponse<T>(T data)
{
    public bool Success => true;
    public T Data { get; } = data;
}

public sealed class ApiErrorDetail(string code, string message)
{
    public string Code { get; } = code;
    public string Message { get; } = message;

}

public sealed class ApiErrorResponse(string code, string message)
{
    public bool Success => false;
    public ApiErrorDetail Error { get; } = new ApiErrorDetail(code, message);

}

public static class ApiResponse
{
    public static ApiSuccessResponse<T> Ok<T>(T data) => new(data);

    public static ApiErrorResponse Fail(string code, string message) => new(code, message);
}