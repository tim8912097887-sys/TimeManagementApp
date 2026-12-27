namespace TimeManagement.Api.DTOs.Tasks;

public sealed class DeleteTaskResponseDto
{
    public Guid Id { get; init; }
    public DateTime DeletedAt { get; init; }
}