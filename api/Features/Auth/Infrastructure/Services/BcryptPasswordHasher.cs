using BCrypt.Net;
using api.Features.Auth.Domain.Services;

namespace api.Features.Auth.Infrastructure.Services;

public class BcryptPasswordHasher : PasswordHasherBase
{
    public override string Hash(string plainPassword)
    {
        return BCrypt.Net.BCrypt.HashPassword(plainPassword);
    }

    public override bool Verify(string plainPassword, string hashedPassword)
    {
        if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(hashedPassword))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
        }
        catch
        {
            return false;
        }
    }
}
