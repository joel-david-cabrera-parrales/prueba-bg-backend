using System.Collections.Generic;
using api.Features.Health.Domain.ValueObjects;

namespace api.Features.Health.Domain.Entities;

public sealed record HealthCheck
{
    public HealthStatus Status { get; init; } = HealthStatus.Healthy;
    public string Message { get; init; } = string.Empty;
    public DateTime CheckedAt { get; init; } = DateTime.UtcNow;
    public Dictionary<string, string> Details { get; init; } = new();
}
