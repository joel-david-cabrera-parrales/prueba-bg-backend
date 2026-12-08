namespace api.Features.Auth.Infrastructure.Persistence;

public class UserOrmEntity
{
    public Guid Id { get; set; }
    public int SerialId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
