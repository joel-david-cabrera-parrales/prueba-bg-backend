using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Repositories;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(SessionId sessionId, CancellationToken ct = default);
    Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default);
    Task<Session?> GetActiveByUserIdAsync(int userSerialId, CancellationToken ct = default);
    Task<IEnumerable<Session>> GetActiveSessionsByUserIdAsync(int userSerialId, CancellationToken ct = default);
    Task<Session> AddAsync(Session session, CancellationToken ct = default);
    Task<Session> UpdateAsync(Session session, CancellationToken ct = default);
    Task DeleteAsync(SessionId sessionId, CancellationToken ct = default);
    Task<bool> ExistsAsync(SessionId sessionId, CancellationToken ct = default);
    Task<int> CountActiveByUserIdAsync(int userSerialId, CancellationToken ct = default);
}
