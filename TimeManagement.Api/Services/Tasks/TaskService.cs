using TimeManagement.Api.Common.Exceptions;
using TimeManagement.Api.Common.Responses;
using TimeManagement.Api.DTOs.Tasks;
using TimeManagement.Api.Entities.Tasks;
using TimeManagement.Api.Repositories.Tasks;
using TimeManagement.Api.Validation.Tasks;
using TaskStatus = TimeManagement.Api.Entities.Tasks.TaskStatus;

namespace TimeManagement.Api.Services.Tasks;

public sealed class TaskService(ITaskRepository taskRepository) : ITaskService
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public async Task<TaskResponseDto> CreateAsync(
        CreateTaskRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var (title, priority, estimatedDuration) = TaskValidator.ValidateCreate(request);

        var now = DateTime.UtcNow;
        var entity = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Priority = priority,
            EstimatedDuration = estimatedDuration,
            Status = TaskStatus.PENDING,
            DeletedAt = null,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _taskRepository.AddAsync(entity, cancellationToken);
        return MapToResponseDto(entity);
    }

    public async Task<TaskListResponseDto> GetAllAsync(
        TaskStatus? status,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _taskRepository.GetPagedAsync(status, page, limit, cancellationToken);

        var totalPages = total == 0
            ? 0
            : (int)Math.Ceiling((double)total / limit);

        return new TaskListResponseDto
        {
            Items = items.Select(MapToListItemDto).ToList(),
            Pagination = new PaginationDto
            {
                Page = page,
                Limit = limit,
                Total = total,
                TotalPages = totalPages
            }
        };
    }

    public async Task<TaskResponseDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(
                StatusCodes.Status404NotFound,
                ErrorCodes.TaskNotFound,
                "任務不存在或已刪除");

        return MapToResponseDto(entity);
    }

    public async Task<TaskResponseDto> UpdateAsync(
        Guid id,
        UpdateTaskRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var (
    hasTitle, title,
    hasPriority, priority,
    hasEstimatedDuration, estimatedDuration,
    hasStatus, status) = TaskValidator.ValidateUpdate(request);

        var entity = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(
                StatusCodes.Status404NotFound,
                ErrorCodes.TaskNotFound,
                "任務不存在或已刪除");

        if (hasTitle)
        {
            entity.Title = title!;
        }

        if (hasPriority)
        {
            entity.Priority = priority!.Value;
        }

        if (hasEstimatedDuration)
        {
            entity.EstimatedDuration = estimatedDuration;
        }

        if (hasStatus)
        {
            entity.Status = status!.Value;
        }

        entity.UpdatedAt = DateTime.UtcNow;

        await _taskRepository.SaveChangesAsync(cancellationToken);
        return MapToResponseDto(entity);
    }

    public async Task<DeleteTaskResponseDto> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        
        var entity = await _taskRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException(
                StatusCodes.Status404NotFound,
                ErrorCodes.TaskNotFound,
                "任務不存在或已刪除");

        var now = DateTime.UtcNow;
        entity.DeletedAt = now;
        entity.UpdatedAt = now;

        await _taskRepository.SaveChangesAsync(cancellationToken);

        return new DeleteTaskResponseDto
        {
            Id = entity.Id,
            DeletedAt = now
        };
    }

    private static TaskResponseDto MapToResponseDto(TaskItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Priority = entity.Priority.ToString(),
        EstimatedDuration = entity.EstimatedDuration,
        Status = entity.Status.ToString(),
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    private static TaskListItemDto MapToListItemDto(TaskItem entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Priority = entity.Priority.ToString(),
        EstimatedDuration = entity.EstimatedDuration,
        Status = entity.Status.ToString(),
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };
}