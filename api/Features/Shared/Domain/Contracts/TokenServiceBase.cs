namespace api.Features.Shared.Domain.Contracts;

public abstract class TokenServiceBase
{
    public abstract string GenerateToken(Guid userId, string email, IEnumerable<string>? roles = null);
    public abstract bool ValidateToken(string token);
    public abstract string? GetUsernameFromToken(string token);
    public abstract Guid? GetUserIdFromToken(string token);
}
