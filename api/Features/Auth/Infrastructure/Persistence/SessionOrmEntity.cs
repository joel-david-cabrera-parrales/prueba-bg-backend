namespace api.Features.Auth.Infrastructure.Persistence;

public class SessionOrmEntity
{
    public Guid Id { get; set; }
    public int SerialId { get; set; }
    public int UserId { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
