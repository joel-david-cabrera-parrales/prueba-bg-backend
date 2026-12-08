using System.Threading;
using System.Threading.Tasks;
using api.Features.Health.Application.Contracts;
using api.Features.Health.Application.Dtos;
using api.Features.Health.Domain.UseCases;

namespace api.Features.Health.Application.Services;

public class HealthApplicationService : HealthApplicationServiceBase
{
    private readonly HealthCheckUseCase _healthCheckUseCase;

    public HealthApplicationService(HealthCheckUseCase healthCheckUseCase)
    {
        _healthCheckUseCase = healthCheckUseCase;
    }

    public override async Task<HealthResponseDto> CheckHealthAsync(CancellationToken ct = default)
    {
        var healthCheck = await _healthCheckUseCase.ExecuteAsync(ct);

        return new HealthResponseDto
        {
            Status = healthCheck.Status.Value,
            Message = healthCheck.Message,
            CheckedAt = healthCheck.CheckedAt,
            Database = healthCheck.Details.TryGetValue("Database", out var db) ? db : "unknown",
            Details = healthCheck.Details
        };
    }
}
