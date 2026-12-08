namespace api.Features.Health.Domain.ValueObjects;

public sealed record HealthStatus
{
    public string Value { get; init; } = string.Empty;

    public static HealthStatus Healthy => new() { Value = "Healthy" };
    public static HealthStatus Unhealthy => new() { Value = "Unhealthy" };
    public static HealthStatus Degraded => new() { Value = "Degraded" };
}
