using Microsoft.AspNetCore.Mvc;
using TimeManagement.Api.Common.Responses;
using TimeManagement.Api.DTOs.Tasks;
using TimeManagement.Api.Services.Tasks;
using TimeManagement.Api.Validation.Tasks;

namespace TimeManagement.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    private readonly ITaskService _taskService = taskService;


    [HttpPost]
    [RequireJsonContentType]
    public async Task<IActionResult> Create(
        [FromBody] CreateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(
            nameof(GetOne),
            new { id = result.Id },
            ApiResponse.Ok(result));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] GetTasksQueryDto query,
        CancellationToken cancellationToken)
    {
        var hasStatusParam = Request.Query.ContainsKey("status");
        var (status, page, limit) = TaskValidator.ValidateQuery(query, hasStatusParam);

        var result = await _taskService.GetAllAsync(status, page, limit, cancellationToken);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(
        string id,
        CancellationToken cancellationToken)
    {
        var taskId = TaskValidator.ParseTaskId(id);
        var result = await _taskService.GetByIdAsync(taskId, cancellationToken);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpPatch("{id}")]
    [RequireJsonContentType]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        var taskId = TaskValidator.ParseTaskId(id);
        var result = await _taskService.UpdateAsync(taskId, request, cancellationToken);
        return Ok(ApiResponse.Ok(result));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var taskId = TaskValidator.ParseTaskId(id);
        var result = await _taskService.DeleteAsync(taskId, cancellationToken);
        return Ok(ApiResponse.Ok(result));
    }
}