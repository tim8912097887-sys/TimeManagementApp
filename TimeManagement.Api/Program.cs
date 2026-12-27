using Microsoft.EntityFrameworkCore;
using TimeManagement.Api.Data;
using TimeManagement.Api.Repositories.Tasks;
using TimeManagement.Api.Services.Tasks;
using TimeManagement.Api.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;
using TimeManagement.Api.Common.Responses;
using TimeManagement.Api.Common.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new OptionalJsonConverterFactory());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors)
                .Select(x => x.ErrorMessage)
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
