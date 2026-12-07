using BCrypt.Net;
using api.Features.Shared.Domain.Contracts;

namespace api.Features.Shared.Infrastructure.Adapters;

public class BcryptPasswordHasherAdapter : PasswordHasherBase
{
    public override string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public override bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
        catch
        {
            return false;
        }
    }
}
