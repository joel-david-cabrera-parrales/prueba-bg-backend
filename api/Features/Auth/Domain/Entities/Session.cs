using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Entities;

public sealed class Session
{
    public SessionId Id { get; private set; }
    public UserId UserId { get; private set; }
    public AccessToken AccessToken { get; private set; }
    public RefreshToken RefreshToken { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    private Session()
    {
        Id = SessionId.CreateNew();
        UserId = UserId.CreateNew();
        AccessToken = AccessToken.Create(string.Empty);
        RefreshToken = RefreshToken.Create(string.Empty);
    }

    private Session(SessionId id, UserId userId, AccessToken accessToken, RefreshToken refreshToken, DateTime expiresAt)
    {
        Id = id;
        UserId = userId;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        ExpiresAt = expiresAt;
        IsRevoked = false;
        CreatedAt = DateTime.UtcNow;
    }

    internal Session(SessionId id, UserId userId, AccessToken accessToken, RefreshToken refreshToken, DateTime expiresAt, bool isRevoked, DateTime createdAt, DateTime? revokedAt)
    {
        Id = id;
        UserId = userId;
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        ExpiresAt = expiresAt;
        IsRevoked = isRevoked;
        CreatedAt = createdAt;
        RevokedAt = revokedAt;
    }

    public static Session Create(SessionId id, UserId userId, AccessToken accessToken, RefreshToken refreshToken, TimeSpan expiration)
    {
        var expiresAt = DateTime.UtcNow.Add(expiration);
        return new Session(id, userId, accessToken, refreshToken, expiresAt);
    }

    public void Revoke()
    {
        if (IsRevoked)
            return;

        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
    }

    public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;

    public bool IsValid() => !IsRevoked && !IsExpired();

    public void RefreshTokens(AccessToken newAccessToken, RefreshToken newRefreshToken, TimeSpan expiration)
    {
        AccessToken = newAccessToken;
        RefreshToken = newRefreshToken;
        ExpiresAt = DateTime.UtcNow.Add(expiration);
        RevokedAt = null;
        IsRevoked = false;
    }
}
