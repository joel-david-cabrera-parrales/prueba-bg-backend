using System.Threading;
using System.Threading.Tasks;

namespace api.Features.Shared.Infrastructure.Contracts;

public abstract class UnitOfWorkBase : IAsyncDisposable
{
    public abstract RepositoryBase<T> Repository<T>() where T : class;
    public abstract Task<int> SaveChangesAsync(CancellationToken ct = default);
    public abstract ValueTask DisposeAsync();
}
