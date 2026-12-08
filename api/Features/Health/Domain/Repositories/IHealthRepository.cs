using System.Threading;
using System.Threading.Tasks;
using api.Features.Health.Domain.Entities;

namespace api.Features.Health.Domain.Repositories;

public interface IHealthRepository
{
    Task<HealthCheck> CheckConnectionAsync(CancellationToken ct = default);
}
