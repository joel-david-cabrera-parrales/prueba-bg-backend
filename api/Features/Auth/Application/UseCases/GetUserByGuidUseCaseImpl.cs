using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Entities;
using api.Features.Auth.Domain.Exceptions;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.UseCases;

namespace api.Features.Auth.Application.UseCases;

public class GetUserByGuidUseCaseImpl : GetUserByGuidUseCase
{
    private readonly IUserRepository _userRepository;

    public GetUserByGuidUseCaseImpl(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public override async Task<User?> ExecuteAsync(Guid guid, CancellationToken ct = default)
    {
        var user = await _userRepository.GetUserByGuidAsync(guid, ct);
        if (user is null)
            throw new UserNotFoundException($"No se encontró el usuario con identificador {guid}.");
        return user;
    }
}