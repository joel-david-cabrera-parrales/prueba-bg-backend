using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace api.Features.Shared.Application.Contracts;

/// <summary>
/// Contrato de servicio de aplicación para sembrar usuarios semilla.
/// </summary>
public abstract class SeedApplicationServiceBase
{
    public abstract Task<List<ResultadoUsuarioDto>> EjecutarSeedAsync(CancellationToken ct = default);

    public record ResultadoUsuarioDto(string Email, bool Creado, string Mensaje);
}