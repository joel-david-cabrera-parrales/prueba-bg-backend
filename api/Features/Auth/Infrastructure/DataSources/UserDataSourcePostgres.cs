using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using api.Features.Auth.Domain.DataSources;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Mappers;
using api.Features.Auth.Infrastructure.Persistence;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Infrastructure.Persistence;

namespace api.Features.Auth.Infrastructure.DataSources;

public class UserDataSourcePostgres : UserDataSourceContract
{
    private readonly AppDbContext _context;
    private readonly TransactionContextContract _transactionContext;

    public UserDataSourcePostgres(AppDbContext context, TransactionContextContract transactionContext)
    {
        _context = context;
        _transactionContext = transactionContext;
    }

    private DbSet<UserOrmEntity> GetRepo()
    {
        var transactionalContext = _transactionContext.GetCurrentContext() as AppDbContext;
        return transactionalContext is not null
            ? transactionalContext.Users
            : _context.Users;
    }

    public override async Task<User?> FindByIdAsync(UserId userId, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(u => u.Id == userId.Value, ct);
        return entity is null ? null : UserOrmMapper.ToDomain(entity);
    }

    public override async Task<User?> FindByEmailAsync(Email email, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(u => u.Email == email.Value, ct);
        return entity is null ? null : UserOrmMapper.ToDomain(entity);
    }

    public override async Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct = default)
    {
        var repo = GetRepo();
        return await repo.AnyAsync(u => u.Email == email.Value, ct);
    }

    public override async Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = UserOrmMapper.ToOrmEntity(user);
        var entry = await repo.AddAsync(entity, ct);
        return UserOrmMapper.ToDomain(entry.Entity);
    }

    public override async Task<User> UpdateAsync(User user, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(u => u.Id == user.Id.Value, ct);
        if (entity is null)
            throw new KeyNotFoundException($"User with id {user.Id.Value} not found.");

        entity.Email = user.Email.Value;
        entity.PasswordHash = user.PasswordHash.Value;
        entity.IsActive = user.IsActive;
        entity.UpdatedAt = user.UpdatedAt;

        repo.Update(entity);
        return UserOrmMapper.ToDomain(entity);
    }

    public override async Task<User?> GetUserByGuidAsync(Guid guid, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(u => u.Id == guid, ct);
        return entity is null ? null : UserOrmMapper.ToDomain(entity);
    }

    public override async Task<User?> GetUserBySerialIdAsync(int serialId, CancellationToken ct = default)
    {
        var repo = GetRepo();
        var entity = await repo.FirstOrDefaultAsync(u => u.SerialId == serialId, ct);
        return entity is null ? null : UserOrmMapper.ToDomain(entity);
    }
}
