using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(UserId userId, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(Email email, CancellationToken ct = default);
    Task<User> AddAsync(User user, CancellationToken ct = default);
    Task<User> UpdateAsync(User user, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct = default);
    Task<User?> GetUserByGuidAsync(Guid guid, CancellationToken ct = default);
    Task<User?> GetUserBySerialIdAsync(int serialId, CancellationToken ct = default);
}
