using System.Collections.Generic;

namespace api.Features.Health.Application.Dtos;

public sealed record HealthResponseDto
{
    public string Status { get; init; } = "Healthy";
    public string Message { get; init; } = string.Empty;
    public DateTime CheckedAt { get; init; } = DateTime.UtcNow;
    public string Database { get; init; } = string.Empty;
    public Dictionary<string, string> Details { get; init; } = new();
}
