namespace api.Features.Shared.Domain.Contracts;

public abstract class PasswordHasherBase
{
    public abstract string HashPassword(string password);
    public abstract bool VerifyPassword(string password, string hashedPassword);
}
