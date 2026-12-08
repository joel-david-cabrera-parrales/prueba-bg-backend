using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Application.Contracts;
using api.Features.Auth.Application.Dtos;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.UseCases;
using api.Features.Shared.Domain.Contracts;
using Email = api.Features.Auth.Domain.ValueObjects.Email;
using RefreshToken = api.Features.Auth.Domain.ValueObjects.RefreshToken;
using SessionId = api.Features.Auth.Domain.ValueObjects.SessionId;
using UserId = api.Features.Auth.Domain.ValueObjects.UserId;

namespace api.Features.Auth.Application.Services;

public class AuthApplicationService : AuthApplicationServiceBase
{
    private readonly UnitOfWork _unitOfWork;
    private readonly LoginUseCaseContract _loginUseCase;
    private readonly RefreshSessionUseCaseContract _refreshSessionUseCase;
    private readonly RevokeSessionUseCaseContract _revokeSessionUseCase;
    private readonly RevokeAllUserSessionsUseCaseContract _revokeAllUserSessionsUseCase;

    public AuthApplicationService(
        UnitOfWork unitOfWork,
        LoginUseCaseContract loginUseCase,
        RefreshSessionUseCaseContract refreshSessionUseCase,
        RevokeSessionUseCaseContract revokeSessionUseCase,
        RevokeAllUserSessionsUseCaseContract revokeAllUserSessionsUseCase)
    {
        _unitOfWork = unitOfWork;
        _loginUseCase = loginUseCase;
        _refreshSessionUseCase = refreshSessionUseCase;
        _revokeSessionUseCase = revokeSessionUseCase;
        _revokeAllUserSessionsUseCase = revokeAllUserSessionsUseCase;
    }

    public override async Task<AuthResponseDto> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var result = await _loginUseCase.ExecuteAsync(new LoginCommand
            {
                Email = Email.Create(email),
                Password = password
            }, ct);

            return new AuthResponseDto
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                ExpiresAt = result.ExpiresAt,
                TokenType = "Bearer",
                UserId = result.UserId.Value
            };
        }, ct);
    }

    public override async Task<AuthResponseDto> RefreshAsync(Guid userId, string refreshToken, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var result = await _refreshSessionUseCase.ExecuteAsync(new RefreshSessionCommand
            {
                RefreshToken = RefreshToken.Create(refreshToken)
            }, ct);

            return new AuthResponseDto
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                ExpiresAt = result.ExpiresAt,
                TokenType = "Bearer",
                UserId = result.UserId.Value
            };
        }, ct);
    }

    public override async Task RevokeAsync(Guid userId, Guid sessionId, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync<bool>(async () =>
        {
            await _revokeSessionUseCase.ExecuteAsync(new RevokeSessionCommand
            {
                SessionId = SessionId.Create(sessionId),
                Reason = null
            }, ct);
            return true;
        }, ct);
    }

    public override async Task RevokeAllAsync(Guid userId, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync<bool>(async () =>
        {
            await _revokeAllUserSessionsUseCase.ExecuteAsync(new RevokeAllUserSessionsCommand
            {
                UserId = UserId.Create(userId)
            }, ct);
            return true;
        }, ct);
    }
}
