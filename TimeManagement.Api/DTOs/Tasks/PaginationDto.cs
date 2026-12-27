namespace TimeManagement.Api.DTOs.Tasks;
public sealed class PaginationDto
{
    public int Page { get; init; }
    public int Limit { get; init; }
    public int Total { get; init; }
    public int TotalPages { get; init; }
}