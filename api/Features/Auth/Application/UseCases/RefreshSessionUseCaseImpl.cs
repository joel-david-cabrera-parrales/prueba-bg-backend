using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.Services;
using api.Features.Auth.Domain.UseCases;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Shared.Domain.Contracts;

namespace api.Features.Auth.Application.UseCases;

public class RefreshSessionUseCaseImpl : RefreshSessionUseCaseContract
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IUserRepository _userRepository;
    private readonly TokenServiceBase _tokenService;

    public RefreshSessionUseCaseImpl(
        ISessionRepository sessionRepository,
        IUserRepository userRepository,
        TokenServiceBase tokenService)
    {
        _sessionRepository = sessionRepository;
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public override async Task<RefreshSessionResult> ExecuteAsync(RefreshSessionCommand command, CancellationToken ct = default)
    {
        var session = await FindSessionByRefreshTokenAsync(command.RefreshToken, ct)
            ?? throw new TokenExpiredException("Refresh token inválido o no encontrado.");

        if (!session.IsValid())
        {
            if (session.IsExpired())
                throw new TokenExpiredException("La sesión ha expirado.");

            throw new SessionNotFoundException(session.Id);
        }

        var newAccessToken = _tokenService.GenerateToken(session.UserId.ToString());
        var newRefreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

        session.RefreshTokens(
            AccessToken.Create(newAccessToken),
            RefreshToken.Create(newRefreshToken),
            TimeSpan.FromMinutes(60));

        var updatedSession = await _sessionRepository.UpdateAsync(session, ct);

        var user = await _userRepository.GetUserBySerialIdAsync(updatedSession.UserId, ct)
            ?? throw new UserNotFoundException($"No se encontró el usuario con identificador {updatedSession.UserId}.");

        return new RefreshSessionResult
        {
            AccessToken = updatedSession.AccessToken.Value,
            RefreshToken = updatedSession.RefreshToken.Value,
            ExpiresAt = updatedSession.ExpiresAt,
            UserId = user.Id
        };
    }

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
}
