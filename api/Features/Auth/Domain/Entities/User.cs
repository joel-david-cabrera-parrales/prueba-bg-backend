using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Entities;

public sealed class User
{
    public UserId Id { get; private set; }
    public int SerialId { get; private set; }
    public Email Email { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private User()
    {
        Id = UserId.CreateNew();
        SerialId = 0;
        Email = Email.Create(string.Empty);
        PasswordHash = PasswordHash.Create(string.Empty);
    }

    private User(UserId id, Email email, PasswordHash passwordHash, bool isActive = true)
    {
        Id = id;
        SerialId = 0;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
    }

    internal User(UserId id, int serialId, Email email, PasswordHash passwordHash, bool isActive, DateTime createdAt, DateTime? updatedAt)
    {
        Id = id;
        SerialId = serialId;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static User Create(UserId id, Email email, PasswordHash passwordHash, bool isActive = true)
    {
        return new User(id, email, passwordHash, isActive);
    }

    public void UpdateEmail(Email newEmail)
    {
        Email = newEmail;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePasswordHash(PasswordHash newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
