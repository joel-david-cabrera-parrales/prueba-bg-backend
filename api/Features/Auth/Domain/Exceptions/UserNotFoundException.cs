using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Exceptions;

public sealed class UserNotFoundException : DomainException
{
    public UserNotFoundException(Email email)
        : base($"No se encontró un usuario activo con el correo '{email}'.")
    {
        Email = email;
    }

    public UserNotFoundException(UserId userId)
        : base($"No se encontró un usuario activo con ID '{userId}'.")
    {
        UserId = userId;
    }

    public UserNotFoundException(string message) : base(message)
    {
    }

    public Email? Email { get; }
    public UserId? UserId { get; }
}
