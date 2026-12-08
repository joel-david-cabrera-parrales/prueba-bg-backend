namespace api.Features.Sales.Domain.ValueObjects;

public sealed record Money(decimal Amount)
{
    public static Money Zero => new(0);
}
