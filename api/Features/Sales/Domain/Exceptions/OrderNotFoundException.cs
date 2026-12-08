namespace api.Features.Sales.Domain.Exceptions;

using api.Features.Shared.Domain.Exceptions;

public sealed class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(string message) : base(message) { }
}
