using System.Text.Json.Serialization;

namespace TimeManagement.Api.DTOs.Tasks;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CreateTaskRequestDto
{
    public string? Title { get; set; }
    public string? Priority { get; set; }
    public int? EstimatedDuration { get; set; }
}