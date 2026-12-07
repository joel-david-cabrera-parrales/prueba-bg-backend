namespace api.Features.Auth.Domain.Exceptions;

public sealed class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException() : base("Credenciales inválidas. El correo o la contraseña son incorrectos.")
    {
    }

    public InvalidCredentialsException(string message) : base(message)
    {
    }
}
