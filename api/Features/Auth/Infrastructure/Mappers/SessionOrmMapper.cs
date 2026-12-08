using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Persistence;

namespace api.Features.Auth.Infrastructure.Mappers;

public static class SessionOrmMapper
{
    public static SessionOrmEntity ToOrmEntity(Session session)
    {
        return new SessionOrmEntity
        {
            Id = session.Id.Value,
            SerialId = session.SerialId,
            UserId = session.UserId,
            AccessToken = session.AccessToken.Value,
            RefreshToken = session.RefreshToken.Value,
            ExpiresAt = session.ExpiresAt,
            IsRevoked = session.IsRevoked,
            CreatedAt = session.CreatedAt,
            RevokedAt = session.RevokedAt
        };
    }

    public static Session ToDomain(SessionOrmEntity ormEntity)
    {
        return new Session(
            SessionId.Create(ormEntity.Id),
            ormEntity.SerialId,
            ormEntity.UserId,
            AccessToken.Create(ormEntity.AccessToken),
            RefreshToken.Create(ormEntity.RefreshToken),
            ormEntity.ExpiresAt,
            ormEntity.IsRevoked,
            ormEntity.CreatedAt,
            ormEntity.RevokedAt
        );
    }
}
