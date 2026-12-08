using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Interfaces;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RevokeAllUserSessionsUseCaseContract
{
    public abstract Task ExecuteAsync(RevokeAllUserSessionsCommand command, CancellationToken ct = default);
}
