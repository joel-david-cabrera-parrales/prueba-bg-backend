using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.UseCases;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain;

namespace api.Features.Auth.Application.UseCases;

public class RevokeSessionUseCaseImpl : RevokeSessionUseCaseContract
{
    private readonly ISessionRepository _sessionRepository;

    public RevokeSessionUseCaseImpl(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public override async Task ExecuteAsync(RevokeSessionCommand command, CancellationToken ct = default)
    {
        var session = await _sessionRepository.GetByIdAsync(command.SessionId, ct)
            ?? throw new SessionNotFoundException(command.SessionId);

        session.Revoke();
        await _sessionRepository.UpdateAsync(session, ct);

        DomainEvents.Raise(new SessionRevoked(session.Id, session.UserId));
    }
}
