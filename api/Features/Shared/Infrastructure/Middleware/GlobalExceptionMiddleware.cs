using System.Net;
using System.Text.Json;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Shared.Infrastructure.Responses;
using Serilog;
using DomainException = api.Features.Shared.Domain.Exceptions.DomainException;
using AuthDomainException = api.Features.Auth.Domain.Exceptions.DomainException;
using AuthInvalidCredentialsException = api.Features.Auth.Domain.Exceptions.InvalidCredentialsException;
using AuthTokenExpiredException = api.Features.Auth.Domain.Exceptions.TokenExpiredException;
using AuthUserNotFoundException = api.Features.Auth.Domain.Exceptions.UserNotFoundException;
using AuthSessionNotFoundException = api.Features.Auth.Domain.Exceptions.SessionNotFoundException;
using AuthMaxSessionsExceededException = api.Features.Auth.Domain.Exceptions.MaxSessionsExceededException;

namespace api.Features.Shared.Infrastructure.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (AuthInvalidCredentialsException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (AuthTokenExpiredException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (InsufficientStockException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.Conflict, ex.Message);
        }
        catch (AuthMaxSessionsExceededException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.Conflict, ex.Message);
        }
        catch (ProductNotFoundException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (CartNotFoundException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (OrderNotFoundException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (AuthUserNotFoundException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (AuthSessionNotFoundException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (AuthDomainException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteErrorAsync(context, ex, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción no controlada en {Path} {Method}", context.Request.Path, context.Request.Method);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ApiResponse(false, null, "Error interno del servidor", (int)HttpStatusCode.InternalServerError);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception ex, HttpStatusCode statusCode, string message)
    {
        _logger.LogWarning(ex, "Excepción controlada en {Path} {Method}: {Message}", context.Request.Path, context.Request.Method, message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ApiResponse(false, null, message, (int)statusCode);

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
