using TimeManagement.Api.DTOs.Tasks;
using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;

namespace TimeManagement.Api.Services.Tasks;

public interface ITaskService
{
    Task<TaskResponseDto> CreateAsync(
        CreateTaskRequestDto request,
        CancellationToken cancellationToken = default);

    Task<TaskListResponseDto> GetAllAsync(
        TaskStatus? status,
        int page,
        int limit,
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TaskResponseDto> UpdateAsync(
        Guid id,
        UpdateTaskRequestDto request,
        CancellationToken cancellationToken = default);

    Task<DeleteTaskResponseDto> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}