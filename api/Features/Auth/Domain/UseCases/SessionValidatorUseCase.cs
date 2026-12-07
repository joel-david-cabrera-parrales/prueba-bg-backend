using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.UseCases;

public abstract class SessionValidatorUseCase
{
    private readonly ISessionRepository _sessionRepository;

    protected SessionValidatorUseCase(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<bool> ExecuteAsync(Guid sessionId, CancellationToken ct = default)
    {
        var sessionIdVo = SessionId.Create(sessionId);
        var session = await _sessionRepository.GetByIdAsync(sessionIdVo, ct);
        return session is not null && session.IsValid();
    }
}
