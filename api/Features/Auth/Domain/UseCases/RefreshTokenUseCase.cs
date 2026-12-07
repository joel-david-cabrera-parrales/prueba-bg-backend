using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Dtos;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RefreshTokenUseCase
{
    private readonly ISessionRepository _sessionRepository;

    protected RefreshTokenUseCase(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<AuthResult> ExecuteAsync(RefreshTokenCommand command, CancellationToken ct = default)
    {
        var refreshToken = RefreshToken.Create(command.RefreshToken);

        var session = await FindSessionByRefreshTokenAsync(refreshToken, ct)
            ?? throw new TokenExpiredException("Refresh token inválido o no encontrado.");

        if (!session.IsValid())
        {
            if (session.IsExpired())
                throw new TokenExpiredException("La sesión ha expirado.");

            throw new SessionNotFoundException(session.Id);
        }

        var newAccessToken = AccessToken.Create(GeneratePlaceholderToken());
        var newRefreshToken = RefreshToken.Create(GeneratePlaceholderToken());

        session.RefreshTokens(newAccessToken, newRefreshToken, AccessTokenExpiration);

        var updatedSession = await _sessionRepository.UpdateAsync(session, ct);

        return new AuthResult
        {
            AccessToken = updatedSession.AccessToken.Value,
            RefreshToken = updatedSession.RefreshToken.Value,
            ExpiresAt = updatedSession.ExpiresAt
        };
    }

    protected abstract TimeSpan AccessTokenExpiration { get; }

    private async Task<Session?> FindSessionByRefreshTokenAsync(RefreshToken refreshToken, CancellationToken ct)
    {
        var sessions = await _sessionRepository.GetAllAsync(ct);
        foreach (var session in sessions)
        {
            if (session.RefreshToken.Value == refreshToken.Value)
                return session;
        }
        return null;
    }

    private static string GeneratePlaceholderToken()
    {
        return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
    }
}
