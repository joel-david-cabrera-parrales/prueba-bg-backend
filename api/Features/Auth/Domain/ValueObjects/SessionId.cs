using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record SessionId
{
    public Guid Value { get; }

    private SessionId(Guid value)
    {
        Value = value;
    }

    public static SessionId Create(Guid value) => new(value);

    public static SessionId CreateNew() => new(Guid.NewGuid());

    public static SessionId FromString(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            throw new InvalidTokenException("SessionId", $"El valor '{value}' no es un GUID válido.");

        return new SessionId(guid);
    }

    public override string ToString() => Value.ToString();
}
