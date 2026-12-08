using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using api.Features.Health.Domain.Entities;
using api.Features.Health.Domain.Repositories;
using api.Features.Shared.Infrastructure.Persistence;

namespace api.Features.Health.Infrastructure.Repositories;

public class EfHealthRepository : IHealthRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<EfHealthRepository> _logger;

    public EfHealthRepository(AppDbContext context, ILogger<EfHealthRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<HealthCheck> CheckConnectionAsync(CancellationToken ct = default)
    {
        var startTime = System.DateTime.UtcNow;
        var canConnect = false;
        string? errorMessage = null;

        try
        {
            canConnect = await _context.Database.CanConnectAsync(ct);
        }
        catch (Exception ex)
        {
            canConnect = false;
            errorMessage = ex.Message;
            _logger.LogError(ex, "Error al conectar a la base de datos {Database}", "main_db");
        }

        var endTime = System.DateTime.UtcNow;
        var durationMs = (endTime - startTime).TotalMilliseconds;

        var details = new Dictionary<string, string>
        {
            { "Database", "main_db" },
            { "Provider", "PostgreSQL" },
            { "ResponseTimeMs", durationMs.ToString("F2") },
            { "CheckedAt", endTime.ToString("o") }
        };

        if (!string.IsNullOrEmpty(errorMessage))
        {
            details["ErrorMessage"] = errorMessage;
        }

        if (canConnect)
        {
            return new HealthCheck
            {
                Status = api.Features.Health.Domain.ValueObjects.HealthStatus.Healthy,
                Message = "Conexión a la base de datos exitosa",
                CheckedAt = endTime,
                Details = details
            };
        }

        return new HealthCheck
        {
            Status = api.Features.Health.Domain.ValueObjects.HealthStatus.Unhealthy,
            Message = string.IsNullOrEmpty(errorMessage)
                ? "No se pudo conectar a la base de datos"
                : $"No se pudo conectar a la base de datos: {errorMessage}",
            CheckedAt = endTime,
            Details = details
        };
    }
}
