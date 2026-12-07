using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Dtos;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.Services;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.UseCases;

public abstract class LoginUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly PasswordHasherBase _passwordHasher;

    protected LoginUseCase(
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        PasswordHasherBase passwordHasher)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResult> ExecuteAsync(LoginCommand command, CancellationToken ct = default)
    {
        var email = Email.Create(command.Email);
        var user = await _userRepository.GetByEmailAsync(email, ct)
            ?? throw new UserNotFoundException(email);

        if (!user.IsActive)
            throw new InvalidCredentialsException("El usuario está inactivo.");

        if (!_passwordHasher.Verify(command.Password, user.PasswordHash.Value))
            throw new InvalidCredentialsException("Contraseña incorrecta.");

        var activeCount = await _sessionRepository.CountActiveByUserIdAsync(user.Id, ct);
        if (activeCount >= MaxSessionsPerUser)
            throw new MaxSessionsExceededException(user.Id, MaxSessionsPerUser);

        var sessionId = SessionId.CreateNew();
        var accessToken = AccessToken.Create(GeneratePlaceholderToken());
        var refreshToken = RefreshToken.Create(GeneratePlaceholderToken());

        var session = Session.Create(sessionId, user.Id, accessToken, refreshToken, AccessTokenExpiration);

        var createdSession = await _sessionRepository.AddAsync(session, ct);

        DomainEvents.Raise(new SessionCreated(createdSession.Id, createdSession.UserId));

        return new AuthResult
        {
            AccessToken = createdSession.AccessToken.Value,
            RefreshToken = createdSession.RefreshToken.Value,
            ExpiresAt = createdSession.ExpiresAt
        };
    }

    protected abstract TimeSpan AccessTokenExpiration { get; }
    protected abstract int MaxSessionsPerUser { get; }

    private static string GeneratePlaceholderToken()
    {
        return Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
    }
}
