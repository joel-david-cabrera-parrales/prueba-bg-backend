using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Application.Dtos;

namespace api.Features.Auth.Application.Contracts;

public abstract class AuthApplicationServiceBase
{
    public abstract Task<AuthResponseDto> LoginAsync(string email, string password, CancellationToken ct = default);
    public abstract Task<AuthResponseDto> RefreshAsync(Guid userId, string refreshToken, CancellationToken ct = default);
    public abstract Task RevokeAsync(Guid userId, Guid sessionId, CancellationToken ct = default);
    public abstract Task RevokeAllAsync(Guid userId, CancellationToken ct = default);
}
