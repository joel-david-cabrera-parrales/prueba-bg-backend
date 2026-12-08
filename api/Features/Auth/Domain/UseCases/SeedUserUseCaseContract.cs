using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Interfaces;

namespace api.Features.Auth.Domain.UseCases;

public abstract class SeedUserUseCase
{
    public abstract Task ExecuteAsync(SeedUserCommand command, CancellationToken ct = default);
}
