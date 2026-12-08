using System.Threading;
using System.Threading.Tasks;

namespace api.Features.Shared.Domain.Contracts;

public abstract class UnitOfWork
{
    public abstract Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct = default);
}
