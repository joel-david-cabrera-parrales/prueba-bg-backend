namespace api.Features.Sales.Infrastructure.Controllers;

using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Application.Services;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/seed")]
public class SeedController : ControllerBase
{
    private readonly ISalesApplicationServiceBase _seedService;

    public SeedController(ISalesApplicationServiceBase seedService) =>
        _seedService = seedService;

    [HttpPost("productos")]
    public async Task<IActionResult> SeedProducts(CancellationToken ct = default)
    {
        var result = await _seedService.SeedProductsAsync(new SeedProductsCommand(), ct);
        return Ok(result);
    }
}
