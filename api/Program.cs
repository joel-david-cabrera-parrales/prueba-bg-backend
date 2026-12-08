using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Serilog;
using api.Features.Auth.Application.Contracts;
using api.Features.Auth.Application.Services;
using api.Features.Auth.Application.UseCases;
using api.Features.Auth.Domain.DataSources;
using api.Features.Auth.Domain.Repositories;
using api.Features.Auth.Domain.Services;
using api.Features.Auth.Domain.UseCases;
using api.Features.Auth.Infrastructure.DataSources;
using api.Features.Auth.Infrastructure.Repositories;
using api.Features.Auth.Infrastructure.Services;
using api.Features.Shared.Application.Contracts;
using api.Features.Shared.Domain.Contracts;
using api.Features.Shared.Domain.UseCases;
using api.Features.Health.Application.UseCases;
using api.Features.Shared.Infrastructure.Adapters;
using api.Features.Shared.Infrastructure.Contracts;
using api.Features.Shared.Infrastructure.Filters;
using api.Features.Shared.Infrastructure.Middleware;
using api.Features.Shared.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Services;
using SharedPasswordHasherBase = api.Features.Shared.Domain.Contracts.PasswordHasherBase;
using AuthSeedApplicationService = api.Features.Auth.Application.Services.SeedApplicationService;
using SalesSeedApplicationService = api.Features.Sales.Application.Services.SeedApplicationService;
using api.Features.Health.Domain.Repositories;
using api.Features.Health.Domain.UseCases;
using api.Features.Health.Application.Contracts;
using api.Features.Health.Application.Services;
using api.Features.Health.Infrastructure.Repositories;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Application.Services;
using api.Features.Sales.Application.UseCases;
using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Infrastructure.DataSources;
using api.Features.Sales.Infrastructure.Repositories;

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

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
        {
            policy
                .WithOrigins("http://localhost:4200", "http://localhost:4201")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    // Add services to the container.
    builder.Services.AddControllers(options =>
    {
        // Filtro JWT no aplicado globalmente; cada ruta decide si requiere autenticación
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
    builder.Services.AddScoped<UnitOfWork, EfUnitOfWork>();

    // Token service (contrato + adaptador JWT)
    builder.Services.AddScoped<TokenServiceBase, JwtTokenAdapter>();

    // Password hasher (contrato + adaptador BCrypt) - Shared
    builder.Services.AddScoped<SharedPasswordHasherBase, BcryptPasswordHasherAdapter>();

    // Password hasher (contrato + adaptador BCrypt) - Auth domain
    builder.Services.AddScoped<api.Features.Auth.Domain.Services.PasswordHasherBase, BcryptPasswordHasher>();

    // Transaction context
    builder.Services.AddScoped<TransactionContextContract, TransactionContext>();
    builder.Services.AddScoped<TransactionContext, TransactionContext>();

    // Data sources
    builder.Services.AddScoped<SessionDataSourceContract, SessionDataSourcePostgres>();
    builder.Services.AddScoped<UserDataSourceContract, UserDataSourcePostgres>();

    // Auth repositories (ahora usan DataSources)
    builder.Services.AddScoped<IUserRepository, EfUserRepository>();
    builder.Services.AddScoped<ISessionRepository, EfSessionRepository>();

    // Auth use cases
    builder.Services.AddScoped<LoginUseCaseContract, LoginUseCaseImpl>();
    builder.Services.AddScoped<RefreshSessionUseCaseContract, RefreshSessionUseCaseImpl>();
    builder.Services.AddScoped<RevokeSessionUseCaseContract, RevokeSessionUseCaseImpl>();
    builder.Services.AddScoped<RevokeAllUserSessionsUseCaseContract, RevokeAllUserSessionsUseCaseImpl>();
    builder.Services.AddScoped<SeedUserUseCase, SeedUserUseCaseImpl>();
    builder.Services.AddScoped<GetUserByGuidUseCase, GetUserByGuidUseCaseImpl>();

    // Auth application services
    builder.Services.AddScoped<SeedApplicationServiceBase, AuthSeedApplicationService>();

    // Auth application service
    builder.Services.AddScoped<AuthApplicationServiceBase, AuthApplicationService>();

    // Health service
    builder.Services.AddScoped<IHealthRepository, EfHealthRepository>();
    builder.Services.AddScoped<HealthCheckUseCase, HealthCheckUseCaseImpl>();
    builder.Services.AddScoped<HealthApplicationServiceBase, HealthApplicationService>();

    // Sales services
    builder.Services.AddScoped<IProductDataSourceContract, ProductDataSourcePostgres>();
    builder.Services.AddScoped<IProductRepository, EfProductRepository>();
    builder.Services.AddScoped<ICartDataSourceContract, CartDataSourcePostgres>();
    builder.Services.AddScoped<ICartRepository, EfCartRepository>();
    builder.Services.AddScoped<IOrderDataSourceContract, OrderDataSourcePostgres>();
    builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();

    // Sales use cases
    builder.Services.AddScoped<SeedProductsUseCaseContract, SeedProductsUseCaseImpl>();
    builder.Services.AddScoped<GetProductsUseCaseContract, GetProductsUseCaseImpl>();
    builder.Services.AddScoped<GetProductByIdUseCaseContract, GetProductByIdUseCaseImpl>();
    builder.Services.AddScoped<GetCartUseCaseContract, GetCartUseCaseImpl>();
    builder.Services.AddScoped<AddToCartUseCaseContract, AddToCartUseCaseImpl>();
    builder.Services.AddScoped<UpdateCartItemUseCaseContract, UpdateCartItemUseCaseImpl>();
    builder.Services.AddScoped<RemoveCartItemUseCaseContract, RemoveCartItemUseCaseImpl>();
    builder.Services.AddScoped<ClearCartUseCaseContract, ClearCartUseCaseImpl>();
    builder.Services.AddScoped<CreateOrderUseCaseContract, CreateOrderUseCaseImpl>();
    builder.Services.AddScoped<GetOrdersUseCaseContract, GetOrdersUseCaseImpl>();
    builder.Services.AddScoped<GetOrderByIdUseCaseContract, GetOrderByIdUseCaseImpl>();
    builder.Services.AddScoped<ValidateStockUseCaseContract, ValidateStockUseCaseImpl>();
    builder.Services.AddScoped<DecreaseStockUseCaseContract, DecreaseStockUseCaseImpl>();

    // Sales application services
    builder.Services.AddScoped<ISalesApplicationServiceBase, SalesSeedApplicationService>();
    builder.Services.AddScoped<IProductApplicationServiceBase, ProductApplicationService>();
    builder.Services.AddScoped<ICartApplicationServiceBase, CartApplicationService>();
    builder.Services.AddScoped<IOrderApplicationServiceBase, OrderApplicationService>();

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

        // Incluir comentarios XML para mostrar documentación en Swagger
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        c.IncludeXmlComments(xmlPath);

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization. Ejemplo: Bearer {token}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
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
    app.UseCors("Frontend");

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
