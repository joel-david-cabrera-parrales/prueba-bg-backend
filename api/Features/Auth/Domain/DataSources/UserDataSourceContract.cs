using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.DataSources;

public abstract class UserDataSourceContract
{
    public abstract Task<User?> FindByIdAsync(UserId userId, CancellationToken ct = default);
    public abstract Task<User?> FindByEmailAsync(Email email, CancellationToken ct = default);
    public abstract Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct = default);
    public abstract Task<User> AddAsync(User user, CancellationToken ct = default);
    public abstract Task<User> UpdateAsync(User user, CancellationToken ct = default);
    public abstract Task<User?> GetUserByGuidAsync(Guid guid, CancellationToken ct = default);
    public abstract Task<User?> GetUserBySerialIdAsync(int serialId, CancellationToken ct = default);
}
