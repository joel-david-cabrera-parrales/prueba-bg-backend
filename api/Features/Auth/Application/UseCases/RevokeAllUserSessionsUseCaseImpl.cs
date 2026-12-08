using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.UseCases;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain;

namespace api.Features.Auth.Application.UseCases;

public class RevokeAllUserSessionsUseCaseImpl : RevokeAllUserSessionsUseCaseContract
{
    private readonly ISessionRepository _sessionRepository;

    public RevokeAllUserSessionsUseCaseImpl(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public override async Task ExecuteAsync(RevokeAllUserSessionsCommand command, CancellationToken ct = default)
    {
        var sessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(command.UserId, ct);
        foreach (var session in sessions)
        {
            session.Revoke();
            await _sessionRepository.UpdateAsync(session, ct);
            DomainEvents.Raise(new SessionRevoked(session.Id, session.UserId));
        }
    }
}
