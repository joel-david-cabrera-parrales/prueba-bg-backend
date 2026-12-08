using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Infrastructure.Responses;

namespace api.Features.Shared.Infrastructure.Filters;

public class JwtAuthorizationFilter : IAsyncAuthorizationFilter
{
    private readonly TokenServiceBase _tokenService;

    public JwtAuthorizationFilter(TokenServiceBase tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var authHeader = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            context.Result = new ObjectResult(new ApiResponse(false, null, "Token de autorización requerido", 401))
            {
                StatusCode = 401
            };
            return;
        }

        var token = authHeader.Substring("Bearer ".Length);

        if (string.IsNullOrEmpty(token) || !_tokenService.ValidateToken(token))
        {
            context.Result = new ObjectResult(new ApiResponse(false, null, "Token inválido o expirado", 401))
            {
                StatusCode = 401
            };
            return;
        }

        var username = _tokenService.GetUsernameFromToken(token);
        var userId = _tokenService.GetUserIdFromToken(token);
        if (string.IsNullOrEmpty(username) || userId is null)
        {
            context.Result = new ObjectResult(new ApiResponse(false, null, "Token no contiene información de usuario válida", 401))
            {
                StatusCode = 401
            };
            return;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.Value.ToString()),
            new(ClaimTypes.Name, username)
        };
        context.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));
        context.HttpContext.Items["AuthenticatedUser"] = username;
        context.HttpContext.Items["UserId"] = userId.Value;
        await Task.CompletedTask;
    }
}
