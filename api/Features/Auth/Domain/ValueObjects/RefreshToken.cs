using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record RefreshToken
{
    public string Value { get; }

    private RefreshToken(string value)
    {
        Value = value;
    }

    public static RefreshToken Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidTokenException("RefreshToken", "No puede estar vacío.");

        return new RefreshToken(value.Trim());
    }

    public override string ToString() => Value;
}
