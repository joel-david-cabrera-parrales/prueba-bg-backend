using System.Threading;
using System.Threading.Tasks;
using api.Features.Health.Domain.Entities;

namespace api.Features.Health.Domain.UseCases;

public abstract class HealthCheckUseCase
{
    public abstract Task<HealthCheck> ExecuteAsync(CancellationToken ct = default);
}
