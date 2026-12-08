namespace api.Features.Sales.Domain.Exceptions;

using api.Features.Shared.Domain.Exceptions;

public sealed class InsufficientStockException : DomainException
{
    public InsufficientStockException(string message) : base(message) { }
}
