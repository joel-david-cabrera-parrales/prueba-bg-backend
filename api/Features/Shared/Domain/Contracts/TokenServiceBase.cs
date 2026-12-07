namespace api.Features.Shared.Domain.Contracts;

public abstract class TokenServiceBase
{
    public abstract string GenerateToken(string username, IEnumerable<string>? roles = null);
    public abstract bool ValidateToken(string token);
    public abstract string? GetUsernameFromToken(string token);
}
