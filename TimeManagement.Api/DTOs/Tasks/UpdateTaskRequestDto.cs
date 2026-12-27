using System.Text.Json.Serialization;
using TimeManagement.Api.Common.Json;

namespace TimeManagement.Api.DTOs.Tasks;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateTaskRequestDto
{
    public Optional<string?> Title { get; set; }
    public Optional<string?> Priority { get; set; }
    public Optional<int?> EstimatedDuration { get; set; }
    public Optional<string?> Status { get; set; }
}