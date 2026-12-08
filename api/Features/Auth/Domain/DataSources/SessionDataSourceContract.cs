using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.DataSources;

public abstract class SessionDataSourceContract
{
    public abstract Task SaveAsync(Session session, CancellationToken ct = default);
    public abstract Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default);
    public abstract Task<Session?> FindByIdAsync(SessionId sessionId, CancellationToken ct = default);
    public abstract Task<IEnumerable<Session>> FindActiveByUserIdAsync(UserId userId, CancellationToken ct = default);
    public abstract Task<Session?> FindByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    public abstract Task RevokeAllByUserIdAsync(UserId userId, CancellationToken ct = default);
    public abstract Task<int> DeleteExpiredAsync(CancellationToken ct = default);
    public abstract Task<bool> ExistsByUserIdAndDeviceAsync(UserId userId, string deviceFingerprint, CancellationToken ct = default);
}
