using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace api.Features.Shared.Infrastructure.Contracts;

public abstract class RepositoryBase<T> where T : class
{
    public abstract Task<T?> GetByIdAsync(object id, CancellationToken ct = default);
    public abstract Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    public abstract Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    public abstract Task<T> AddAsync(T entity, CancellationToken ct = default);
    public abstract Task<T> UpdateAsync(T entity, CancellationToken ct = default);
    public abstract Task DeleteAsync(T entity, CancellationToken ct = default);
    public abstract Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    public abstract Task<int> CountAsync(CancellationToken ct = default);
}
