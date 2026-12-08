using Microsoft.EntityFrameworkCore;

namespace api.Features.Shared.Domain.Contracts;

public abstract class TransactionContextContract
{
    public abstract DbContext? GetCurrentContext();
    public abstract void SetCurrentContext(DbContext? context);
    public abstract void ClearCurrentContext();
}
