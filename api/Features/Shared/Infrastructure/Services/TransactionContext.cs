using System.Threading;
using Microsoft.EntityFrameworkCore;
using api.Features.Shared.Domain.Contracts;

namespace api.Features.Shared.Infrastructure.Services;

public class TransactionContext : TransactionContextContract
{
    private static readonly AsyncLocal<DbContext?> _current = new();

    public override DbContext? GetCurrentContext() => _current.Value;

    public override void SetCurrentContext(DbContext? context)
    {
        _current.Value = context;
    }

    public override void ClearCurrentContext()
    {
        _current.Value = null;
    }
}
