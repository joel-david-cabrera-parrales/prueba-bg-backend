using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidEmailException("El correo electrónico no puede estar vacío.");

        var trimmed = value.Trim();
        if (!IsValidFormat(trimmed))
            throw new InvalidEmailException(trimmed, "No tiene un formato válido.");

        return new Email(trimmed);
    }

    private static bool IsValidFormat(string value)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(value);
            return addr.Address == value;
        }
        catch
        {
            return false;
        }
    }

    public override string ToString() => Value;
}
