using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Value { get; }

    private PasswordHash(string value)
    {
        Value = value;
    }

    public static PasswordHash Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidPasswordHashException("El hash de contraseña no puede estar vacío.");

        return new PasswordHash(value.Trim());
    }

    public override string ToString() => Value;
}
