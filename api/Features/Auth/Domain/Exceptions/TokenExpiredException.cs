namespace api.Features.Auth.Domain.Exceptions;

public sealed class TokenExpiredException : DomainException
{
    public TokenExpiredException() : base("El token ha expirado.")
    {
    }

    public TokenExpiredException(string message) : base(message)
    {
    }
}
