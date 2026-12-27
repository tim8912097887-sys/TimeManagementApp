namespace TimeManagement.Api.DTOs.Tasks;

public sealed class TaskListResponseDto
{
    public IReadOnlyList<TaskListItemDto> Items { get; init; } = Array.Empty<TaskListItemDto>();
    public PaginationDto Pagination { get; init; } = null!;
}