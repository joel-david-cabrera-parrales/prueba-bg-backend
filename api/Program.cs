using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Serilog;
using api.Features.Shared.Infrastructure.Contracts;
using api.Features.Shared.Infrastructure.Persistence;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Infrastructure.Adapters;
using api.Features.Shared.Infrastructure.Filters;
using api.Features.Shared.Infrastructure.Middleware;

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true, reloadOnChange: true)
        .Build())
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Iniciando aplicación Carrito de Compras API");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddControllers(options =>
    {
        options.Filters.Add(typeof(JwtAuthorizationFilter));
    })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.WriteIndented = true;
        });

    // Rutas en minúsculas (afecta también lo que muestra Swagger)
    builder.Services.Configure<Microsoft.AspNetCore.Routing.RouteOptions>(options =>
    {
        options.LowercaseUrls = true;
    });

    // Cadena de conexión a PostgreSQL
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Host=localhost;Port=5442;Database=main_db;Username=postgres;Password=postgres";

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    // Repositorio y Unit of Work (contrato abstracto + implementación EF Core)
    builder.Services.AddScoped(typeof(RepositoryBase<>), typeof(EfRepository<>));
    builder.Services.AddScoped<UnitOfWorkBase, EfUnitOfWork>();

    // Token service (contrato + adaptador JWT)
    builder.Services.AddScoped<TokenServiceBase, JwtTokenAdapter>();

    // Password hasher (contrato + adaptador BCrypt) - Shared
    builder.Services.AddScoped<api.Features.Shared.Domain.Contracts.PasswordHasherBase, BcryptPasswordHasherAdapter>();

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Carrito de Compras API",
            Version = "v1",
            Description = "API para el carrito de compras"
        });
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Carrito API v1");
            c.RoutePrefix = string.Empty; // Swagger disponible en la raíz /
        });
    }

    app.UseGlobalExceptionHandler();

    app.UseRouting();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación terminó inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}
