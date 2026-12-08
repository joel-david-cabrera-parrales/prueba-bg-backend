namespace api.Features.Sales.Domain.Exceptions;

using api.Features.Shared.Domain.Exceptions;

public sealed class CartNotFoundException : DomainException
{
    public CartNotFoundException(string message) : base(message) { }
}
