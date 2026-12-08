using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Interfaces;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RevokeSessionUseCaseContract
{
    public abstract Task ExecuteAsync(RevokeSessionCommand command, CancellationToken ct = default);
}
