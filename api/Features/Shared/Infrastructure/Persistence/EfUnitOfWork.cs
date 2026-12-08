using Microsoft.EntityFrameworkCore;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Infrastructure.Contracts;

namespace api.Features.Shared.Infrastructure.Persistence;

public class EfUnitOfWork : UnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public EfUnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public override async Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            var result = await work();
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public RepositoryBase<T> Repository<T>() where T : class
    {
        if (_repositories.TryGetValue(typeof(T), out var repo))
        {
            return (RepositoryBase<T>)repo;
        }

        var repository = new EfRepository<T>(_context);
        _repositories[typeof(T)] = repository;
        return repository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
