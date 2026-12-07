using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using api.Features.Shared.Infrastructure.Contracts;
using api.Features.Shared.Infrastructure.Persistence;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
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

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.Run();
