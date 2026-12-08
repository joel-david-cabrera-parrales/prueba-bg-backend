using System.Threading;
using System.Threading.Tasks;
using api.Features.Shared.Domain.Interfaces;

namespace api.Features.Shared.Domain.UseCases;

public abstract class SeedUserUseCase
{
    public abstract Task ExecuteAsync(SeedUserCommand command, CancellationToken ct = default);
}