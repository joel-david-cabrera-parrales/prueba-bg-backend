using Microsoft.AspNetCore.Mvc;
using api.Features.Shared.Infrastructure.Responses;

namespace api.Features.Shared.Infrastructure.Responses;

[ApiController]
public abstract class BaseController : ControllerBase
{
    protected IActionResult OkResponse<T>(T? data, string? message = null, int statusCode = 200)
    {
        return StatusCode(statusCode, new ApiResponse<T>(true, data, message ?? "Operación exitosa", statusCode));
    }

    protected IActionResult CreatedResponse<T>(T? data, string? message = null)
    {
        return StatusCode(201, new ApiResponse<T>(true, data, message ?? "Recurso creado correctamente", 201));
    }

    protected IActionResult BadRequestResponse(string? message = null, IEnumerable<ApiError>? errors = null)
    {
        var response = new
        {
            success = false,
            data = (object?)null,
            message = message ?? "Solicitud inválida",
            statusCode = 400,
            timestamp = DateTime.UtcNow.ToString("o"),
            errors
        };
        return StatusCode(400, response);
    }

    protected IActionResult NotFoundResponse(string? message = null)
    {
        return StatusCode(404, new ApiResponse<object?>(false, null, message ?? "Recurso no encontrado", 404));
    }

    protected IActionResult ConflictResponse(string? message = null)
    {
        return StatusCode(409, new ApiResponse<object?>(false, null, message ?? "Conflicto al procesar la solicitud", 409));
    }

    protected IActionResult ServerErrorResponse(string? message = null, Exception? exception = null)
    {
        var msg = message ?? "Error interno del servidor";
        if (exception != null)
        {
            msg += $" | Detalle: {exception.Message}";
        }
        return StatusCode(500, new ApiResponse<object?>(false, null, msg, 500));
    }
}
