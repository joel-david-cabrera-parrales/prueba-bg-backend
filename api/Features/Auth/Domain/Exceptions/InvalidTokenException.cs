namespace api.Features.Auth.Domain.Exceptions;

public sealed class InvalidTokenException : DomainException
{
    public InvalidTokenException() : base("El token no es válido.")
    {
    }

    public InvalidTokenException(string message) : base(message)
    {
    }

    public InvalidTokenException(string tokenType, string message)
        : base($"El {tokenType} no es válido. {message}")
    {
        TokenType = tokenType;
    }

    public string? TokenType { get; }
}
