namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record CreateOrderCommand
{
    public UserId UserId { get; init; } = new(Guid.Empty);
    public IEnumerable<CreateOrderItemCommand> Items { get; init; } = Enumerable.Empty<CreateOrderItemCommand>();
}
