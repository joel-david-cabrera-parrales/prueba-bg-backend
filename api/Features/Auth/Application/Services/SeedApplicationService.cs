using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using api.Features.Auth.Domain.Interfaces;
using api.Features.Auth.Domain.UseCases;
using api.Features.Shared.Application.Contracts;
using api.Features.Shared.Domain.Interfaces;
using api.Features.Shared.Domain.UseCases;

namespace api.Features.Auth.Application.Services;

/// <summary>
/// Servicio de aplicación para sembrar usuarios semilla.
/// Orquesta el caso de uso SeedUserUseCase para los 3 usuarios iniciales.
/// </summary>
public class SeedApplicationService : SeedApplicationServiceBase
{
    private readonly SeedUserUseCase _seedUserUseCase;

    public SeedApplicationService(SeedUserUseCase seedUserUseCase)
    {
        _seedUserUseCase = seedUserUseCase;
    }

    public override async Task<List<ResultadoUsuarioDto>> EjecutarSeedAsync(CancellationToken ct = default)
    {
        var usuarios = new List<UsuarioSemillaDto>
        {
            new("Admin", "Sistema", "admin@carrito.com", "Admin123!"),
            new("Juan", "Pérez", "juan@carrito.com", "User123!"),
            new("María", "González", "maria@carrito.com", "User123!")
        };

        var resultados = new List<ResultadoUsuarioDto>();

        foreach (var usuario in usuarios)
        {
            try
            {
                await _seedUserUseCase.ExecuteAsync(new SeedUserCommand
                {
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Email = usuario.Email,
                    Password = usuario.Password
                }, ct);

                resultados.Add(new ResultadoUsuarioDto(usuario.Email, true, "Usuario creado o ya existente"));
            }
            catch (System.Exception ex)
            {
                resultados.Add(new ResultadoUsuarioDto(usuario.Email, false, ex.Message));
            }
        }

        return resultados;
    }

    private record UsuarioSemillaDto(string Nombre, string Apellido, string Email, string Password);
}
