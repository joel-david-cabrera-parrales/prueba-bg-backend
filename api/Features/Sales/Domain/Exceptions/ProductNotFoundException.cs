namespace api.Features.Sales.Domain.Exceptions;

using api.Features.Shared.Domain.Exceptions;

public sealed class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(string message) : base(message) { }
}
