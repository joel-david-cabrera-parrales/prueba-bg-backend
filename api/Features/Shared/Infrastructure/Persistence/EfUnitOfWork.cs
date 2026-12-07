using Microsoft.EntityFrameworkCore;
using api.Features.Shared.Infrastructure.Contracts;

namespace api.Features.Shared.Infrastructure.Persistence;

public class EfUnitOfWork : UnitOfWorkBase
{
    private readonly AppDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public EfUnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public override RepositoryBase<T> Repository<T>() where T : class
    {
        if (_repositories.TryGetValue(typeof(T), out var repo))
        {
            return (RepositoryBase<T>)repo;
        }

        var repository = new EfRepository<T>(_context);
        _repositories[typeof(T)] = repository;
        return repository;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public override async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
