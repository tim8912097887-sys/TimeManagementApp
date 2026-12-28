using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeManagement.Api.Common.Exceptions;
using TimeManagement.Api.Common.Filters;
using TimeManagement.Api.Common.Json;
using TimeManagement.Api.Common.Responses;
using TimeManagement.Api.Data;
using TimeManagement.Api.Repositories.Tasks;
using TimeManagement.Api.Services.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Add services to the container.

builder.Services
    .AddControllers(options =>
    {
        options.Filters.Add<RejectUnknownQueryParametersFilter>();
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new OptionalJsonConverterFactory());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressMapClientErrors = true;

        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(x => !string.IsNullOrWhiteSpace(x.ErrorMessage)
                    ? x.ErrorMessage
                    : x.Exception?.Message)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var message = string.Join("; ", errors);

            return new BadRequestObjectResult(
                ApiResponse.Fail(
                    ErrorCodes.ValidationError,
                    string.IsNullOrWhiteSpace(message)
                        ? "請求資料驗證失敗"
                        : message
                )
            );
        };
    });

// Register DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});

builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Register middleware
app.UseExceptionHandler();

app.UseStatusCodePages(async statusCodeContext =>
{
    var httpContext = statusCodeContext.HttpContext;
    var response = httpContext.Response;

    if (response.HasStarted)
    {
        return;
    }

    var (errorCode, message) = response.StatusCode switch
    {
        StatusCodes.Status400BadRequest => (ErrorCodes.ValidationError, "請求資料驗證失敗"),
        StatusCodes.Status401Unauthorized => (ErrorCodes.Unauthorized, "未經授權的請求"),
        StatusCodes.Status403Forbidden => (ErrorCodes.Forbidden, "禁止存取"),
        StatusCodes.Status404NotFound => (ErrorCodes.RouteNotFound, "找不到請求的路由"),
        StatusCodes.Status405MethodNotAllowed => (ErrorCodes.MethodNotAllowed, "不支援的 HTTP 方法"),
        StatusCodes.Status415UnsupportedMediaType => (ErrorCodes.UnsupportedMediaType, "不支援的 Content-Type"),
        >= 400 and < 500 => (ErrorCodes.BadRequest, "請求錯誤"),
        _ => (ErrorCodes.InternalServerError, "非預期伺服器錯誤")
    };

    if (HttpMethods.IsHead(httpContext.Request.Method))
    {
        response.ContentType = "application/json; charset=utf-8";
        return;
    }

    await response.WriteAsJsonAsync(
        ApiResponse.Fail(errorCode, message),
        httpContext.RequestAborted);
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
