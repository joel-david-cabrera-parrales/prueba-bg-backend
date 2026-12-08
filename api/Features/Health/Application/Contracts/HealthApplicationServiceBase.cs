using System.Threading;
using System.Threading.Tasks;
using api.Features.Health.Application.Dtos;

namespace api.Features.Health.Application.Contracts;

public abstract class HealthApplicationServiceBase
{
    public abstract Task<HealthResponseDto> CheckHealthAsync(CancellationToken ct = default);
}
