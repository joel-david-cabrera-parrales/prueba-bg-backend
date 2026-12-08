using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Features.Auth.Domain.DataSources;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Mappers;
using api.Features.Auth.Infrastructure.Persistence;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Infrastructure.Persistence;

namespace api.Features.Auth.Infrastructure.DataSources;

public class SessionDataSourcePostgres : SessionDataSourceContract
{
    private readonly AppDbContext _context;
    private readonly TransactionContextContract _transactionContext;

    public SessionDataSourcePostgres(AppDbContext context, TransactionContextContract transactionContext)
    {
        _context = context;
        _transactionContext = transactionContext;
    }

    private DbSet<SessionOrmEntity> GetRepo()
    {
        var transactionalContext = _transactionContext.GetCurrentContext() as AppDbContext;
        return transactionalContext is not null
            ? transactionalContext.Sessions
            : _context.Sessions;
    }

    public override async Task AddAsync(Session session, CancellationToken ct = default)
    {
        var ormEntity = SessionOrmMapper.ToOrmEntity(session);
        var repo = GetRepo();
        await repo.AddAsync(ormEntity, ct);
    }

    public override async Task UpdateAsync(Session session, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var ormEntity = await repo.FirstOrDefaultAsync(existing => existing.Id == session.Id.Value, ct)
            ?? throw new SessionNotFoundException(session.Id);

        SessionOrmMapper.UpdateOrmEntity(session, ormEntity);
    }

    public override async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entities = await repo.ToListAsync(ct);
        return entities.Select(SessionOrmMapper.ToDomain);
    }

    public override async Task<Session?> FindByIdAsync(SessionId sessionId, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(s => s.Id == sessionId.Value, ct);
        return entity is null ? null : SessionOrmMapper.ToDomain(entity);
    }

    public override async Task<IEnumerable<Session>> FindActiveByUserIdAsync(int userSerialId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var repo = GetRepo();
        var entities = await repo
            .Where(s => s.UserId == userSerialId && !s.IsRevoked && s.ExpiresAt > now)
            .ToListAsync(ct);
        return entities.Select(SessionOrmMapper.ToDomain);
    }

    public override async Task<Session?> FindByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(s => s.RefreshToken == refreshToken, ct);
        return entity is null ? null : SessionOrmMapper.ToDomain(entity);
    }

    public override async Task<int> DeleteExpiredAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var repo = GetRepo();
        var result = await repo
            .Where(s => s.ExpiresAt < now)
            .ExecuteDeleteAsync(ct);
        return result;
    }

}
