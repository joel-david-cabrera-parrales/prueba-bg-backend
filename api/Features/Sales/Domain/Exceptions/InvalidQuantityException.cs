namespace api.Features.Sales.Domain.Exceptions;

using api.Features.Shared.Domain.Exceptions;

public sealed class InvalidQuantityException : DomainException
{
    public InvalidQuantityException(string message) : base(message) { }
}
