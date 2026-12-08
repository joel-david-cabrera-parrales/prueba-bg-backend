using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.DataSources;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Mappers;

namespace api.Features.Auth.Infrastructure.Repositories;

public class EfSessionRepository : ISessionRepository
{
    private readonly SessionDataSourceContract _dataSource;

    public EfSessionRepository(SessionDataSourceContract dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<Session?> GetByIdAsync(SessionId sessionId, CancellationToken ct = default)
    {
        return await _dataSource.FindByIdAsync(sessionId, ct);
    }

    public async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dataSource.GetAllAsync(ct);
    }

    public async Task<Session?> GetActiveByUserIdAsync(int userSerialId, CancellationToken ct = default)
    {
        var sessions = await _dataSource.FindActiveByUserIdAsync(userSerialId, ct);
        return sessions.FirstOrDefault();
    }

    public async Task<IEnumerable<Session>> GetActiveSessionsByUserIdAsync(int userSerialId, CancellationToken ct = default)
    {
        return await _dataSource.FindActiveByUserIdAsync(userSerialId, ct);
    }

    public async Task<Session> AddAsync(Session session, CancellationToken ct = default)
    {
        await _dataSource.AddAsync(session, ct);
        return session;
    }

    public async Task<Session> UpdateAsync(Session session, CancellationToken ct = default)
    {
        await _dataSource.UpdateAsync(session, ct);
        return session;
    }

    public async Task DeleteAsync(SessionId sessionId, CancellationToken ct = default)
    {
        // El DataSource no tiene método DeleteAsync directo, se maneja vía Revoke o contexto transaccional
    }

    public async Task<bool> ExistsAsync(SessionId sessionId, CancellationToken ct = default)
    {
        var session = await _dataSource.FindByIdAsync(sessionId, ct);
        return session is not null;
    }

    public async Task<int> CountActiveByUserIdAsync(int userSerialId, CancellationToken ct = default)
    {
        var sessions = await _dataSource.FindActiveByUserIdAsync(userSerialId, ct);
        return sessions.Count();
    }
}
