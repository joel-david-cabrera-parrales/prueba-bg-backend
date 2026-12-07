namespace api.Features.Auth.Domain.Exceptions;

public sealed class InvalidPasswordHashException : DomainException
{
    public InvalidPasswordHashException() : base("El hash de contraseña no es válido.")
    {
    }

    public InvalidPasswordHashException(string message) : base(message)
    {
    }
}
