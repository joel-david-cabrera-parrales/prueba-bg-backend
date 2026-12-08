using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Application.Contracts;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.Services;
using api.Features.Auth.Domain.UseCases;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain;
using api.Features.Shared.Domain.Contracts;
using AuthPasswordHasher = api.Features.Auth.Domain.Services.PasswordHasherBase;

namespace api.Features.Auth.Application.UseCases;

public class LoginUseCaseImpl : LoginUseCaseContract
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly AuthPasswordHasher _passwordHasher;
    private readonly TokenServiceBase _tokenService;

    public LoginUseCaseImpl(
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        AuthPasswordHasher passwordHasher,
        TokenServiceBase tokenService)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public override async Task<LoginResult> ExecuteAsync(LoginCommand command, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email, ct)
            ?? throw new UserNotFoundException(command.Email);

        if (!user.IsActive)
            throw new InvalidCredentialsException("El usuario está inactivo.");

        if (!_passwordHasher.Verify(command.Password, user.PasswordHash.Value))
            throw new InvalidCredentialsException("Contraseña incorrecta.");

        var activeCount = await _sessionRepository.CountActiveByUserIdAsync(user.SerialId, ct);
        if (activeCount >= SessionDomain.DefaultMaxSessionsPerUser)
            throw new MaxSessionsExceededException(user.Id, SessionDomain.DefaultMaxSessionsPerUser);

        var sessionId = SessionId.CreateNew();
        var accessToken = _tokenService.GenerateToken(user.Id.Value, command.Email.Value);
        var refreshToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

        var session = Session.Create(
            sessionId,
            0,
            user.SerialId,
            AccessToken.Create(accessToken),
            RefreshToken.Create(refreshToken),
            TimeSpan.FromMinutes(60));

        var createdSession = await _sessionRepository.AddAsync(session, ct);

        DomainEvents.Raise(new SessionCreated(createdSession.Id, createdSession.UserId));

        return new LoginResult
        {
            AccessToken = createdSession.AccessToken.Value,
            RefreshToken = createdSession.RefreshToken.Value,
            ExpiresAt = createdSession.ExpiresAt,
            UserId = user.Id
        };
    }
}
