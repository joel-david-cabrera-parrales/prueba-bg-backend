using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.ValueObjects;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Domain.Interfaces;
using api.Features.Shared.Domain.UseCases;
using AuthPasswordHasher = api.Features.Auth.Domain.Services.PasswordHasherBase;

namespace api.Features.Auth.Application.UseCases;

public class SeedUserUseCaseImpl : SeedUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly AuthPasswordHasher _passwordHasher;
    private readonly UnitOfWork _unitOfWork;

    public SeedUserUseCaseImpl(
        IUserRepository userRepository,
        AuthPasswordHasher passwordHasher,
        UnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public override async Task ExecuteAsync(SeedUserCommand command, CancellationToken ct = default)
    {
        var email = Email.Create(command.Email);

        var exists = await _userRepository.ExistsByEmailAsync(email, ct);
        if (exists)
            return; // Idempotente: no crea si ya existe

        var hashedPassword = _passwordHasher.Hash(command.Password);

        var user = User.Create(
            UserId.CreateNew(),
            email,
            PasswordHash.Create(hashedPassword),
            isActive: true
        );

        await _unitOfWork.ExecuteAsync<bool>(async () =>
        {
            await _userRepository.AddAsync(user, ct);
            return true;
        }, ct);
    }
}
