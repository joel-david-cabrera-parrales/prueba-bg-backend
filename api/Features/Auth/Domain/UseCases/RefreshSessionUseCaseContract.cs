using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Interfaces;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RefreshSessionUseCaseContract
{
    public abstract Task<RefreshSessionResult> ExecuteAsync(RefreshSessionCommand command, CancellationToken ct = default);
}
