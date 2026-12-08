using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;

namespace api.Features.Auth.Domain.UseCases;

public abstract class GetUserByGuidUseCase
{
    public abstract Task<User?> ExecuteAsync(Guid guid, CancellationToken ct = default);
}