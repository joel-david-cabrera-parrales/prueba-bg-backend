namespace api.Features.Auth.Domain.Services;

public abstract class PasswordHasherBase
{
    public abstract bool Verify(string plainPassword, string hashedPassword);
    public abstract string Hash(string plainPassword);
}
