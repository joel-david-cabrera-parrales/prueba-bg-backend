using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Dtos;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RevokeSessionUseCase
{
    private readonly ISessionRepository _sessionRepository;

    protected RevokeSessionUseCase(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task ExecuteAsync(RevokeSessionCommand command, CancellationToken ct = default)
    {
        var sessionId = SessionId.Create(command.SessionId);
        var session = await _sessionRepository.GetByIdAsync(sessionId, ct)
            ?? throw new SessionNotFoundException(sessionId);

        session.Revoke();
        await _sessionRepository.UpdateAsync(session, ct);

        DomainEvents.Raise(new SessionRevoked(session.Id, session.UserId));
    }
}
