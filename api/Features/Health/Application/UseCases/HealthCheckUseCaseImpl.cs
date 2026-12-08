using System.Threading;
using System.Threading.Tasks;
using api.Features.Health.Domain.Entities;
using api.Features.Health.Domain.Repositories;
using api.Features.Health.Domain.UseCases;

namespace api.Features.Health.Application.UseCases;

public class HealthCheckUseCaseImpl : HealthCheckUseCase
{
    private readonly IHealthRepository _healthRepository;

    public HealthCheckUseCaseImpl(IHealthRepository healthRepository)
    {
        _healthRepository = healthRepository;
    }

    public override async Task<HealthCheck> ExecuteAsync(CancellationToken ct = default)
    {
        return await _healthRepository.CheckConnectionAsync(ct);
    }
}
