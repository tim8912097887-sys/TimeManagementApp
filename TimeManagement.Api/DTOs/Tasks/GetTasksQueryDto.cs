namespace TimeManagement.Api.DTOs.Tasks;
public sealed class GetTasksQueryDto
{
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
}