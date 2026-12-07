namespace api.Features.Auth.Domain.Exceptions;

public sealed class InvalidEmailException : DomainException
{
    public InvalidEmailException() : base("El correo electrónico no es válido.")
    {
    }

    public InvalidEmailException(string message) : base(message)
    {
    }

    public InvalidEmailException(string value, string message)
        : base($"El correo '{value}' no es válido. {message}")
    {
        Value = value;
    }

    public string? Value { get; }
}
