using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Auth.Infrastructure.Persistence;

namespace api.Features.Auth.Infrastructure.Mappers;

public static class UserOrmMapper
{
    public static UserOrmEntity ToOrmEntity(User user)
    {
        return new UserOrmEntity
        {
            Id = user.Id.Value,
            SerialId = user.SerialId,
            Email = user.Email.Value,
            PasswordHash = user.PasswordHash.Value,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    public static User ToDomain(UserOrmEntity ormEntity)
    {
        return new User(
            UserId.Create(ormEntity.Id),
            ormEntity.SerialId,
            Email.Create(ormEntity.Email),
            PasswordHash.Create(ormEntity.PasswordHash),
            ormEntity.IsActive,
            ormEntity.CreatedAt,
            ormEntity.UpdatedAt
        );
    }
}
