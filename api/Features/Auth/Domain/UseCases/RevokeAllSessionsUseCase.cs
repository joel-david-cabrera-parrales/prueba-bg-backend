using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Events;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.UseCases;

public abstract class RevokeAllSessionsUseCase
{
    private readonly ISessionRepository _sessionRepository;

    protected RevokeAllSessionsUseCase(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task ExecuteAsync(Guid userId, CancellationToken ct = default)
    {
        var userIdVo = UserId.Create(userId);
        var sessions = await _sessionRepository.GetActiveSessionsByUserIdAsync(userIdVo, ct);
        foreach (var session in sessions)
        {
            session.Revoke();
            await _sessionRepository.UpdateAsync(session, ct);
            DomainEvents.Raise(new SessionRevoked(session.Id, session.UserId));
        }
    }
}
