using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record AccessToken
{
    public string Value { get; }

    private AccessToken(string value)
    {
        Value = value;
    }

    public static AccessToken Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidTokenException("AccessToken", "No puede estar vacío.");

        return new AccessToken(value.Trim());
    }

    public override string ToString() => Value;
}
