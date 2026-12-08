using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.DataSources;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Mappers;

namespace api.Features.Auth.Infrastructure.Repositories;

public class EfUserRepository : IUserRepository
{
    private readonly UserDataSourceContract _dataSource;

    public EfUserRepository(UserDataSourceContract dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<User?> GetByIdAsync(UserId userId, CancellationToken ct = default)
    {
        return await _dataSource.FindByIdAsync(userId, ct);
    }

    public async Task<User?> GetByEmailAsync(Email email, CancellationToken ct = default)
    {
        return await _dataSource.FindByEmailAsync(email, ct);
    }

    public async Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        return await _dataSource.AddAsync(user, ct);
    }

    public async Task<User> UpdateAsync(User user, CancellationToken ct = default)
    {
        return await _dataSource.UpdateAsync(user, ct);
    }

    public async Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct = default)
    {
        return await _dataSource.ExistsByEmailAsync(email, ct);
    }
}
