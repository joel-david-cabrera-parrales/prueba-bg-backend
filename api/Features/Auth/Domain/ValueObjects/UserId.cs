using api.Features.Auth.Domain.Exceptions;

namespace api.Features.Auth.Domain.ValueObjects;

public sealed record UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        Value = value;
    }

    public static UserId Create(Guid value) => new(value);

    public static UserId CreateNew() => new(Guid.NewGuid());

    public static UserId FromString(string value)
    {
        if (!Guid.TryParse(value, out var guid))
            throw new InvalidTokenException("UserId", $"El valor '{value}' no es un GUID válido.");

        return new UserId(guid);
    }

    public override string ToString() => Value.ToString();
}
