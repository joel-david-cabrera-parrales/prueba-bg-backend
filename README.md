# Ecommerce API — Backend

API REST en ASP.NET Core para autenticación, catálogo, carrito y órdenes. Usa PostgreSQL y Entity Framework Core; la documentación interactiva está disponible con Swagger en Development.

## Stack

- .NET 10 / ASP.NET Core Web API
- PostgreSQL 16
- EF Core y Npgsql
- JWT para endpoints protegidos
- Swagger/OpenAPI y Serilog
- Docker Compose para PostgreSQL y API

## Arquitectura y decisiones

- **Organización por features:** `Auth`, `Sales` y `Health` separan los casos de uso del dominio. `Shared` contiene persistencia, filtros, middleware y contratos comunes.
- **Responsabilidades por capa:** los controllers reciben HTTP/DTOs; los servicios de aplicación coordinan casos de uso; el dominio contiene entidades y reglas; Infrastructure implementa EF Core, PostgreSQL, JWT y BCrypt.
- **Persistencia:** los repositorios y data sources aíslan EF Core. `UnitOfWork` agrupa la creación de la orden, el descuento de stock y el vaciado del carrito en una transacción.
- **Reglas autoritativas en el backend:** el servidor valida stock y calcula el descuento del 10% cuando el subtotal supera `$100`; el frontend solo presenta una estimación.
- **Esquema SQL explícito:** las tablas se inicializan desde `docker/postgres/initdb/01-init.sql`, no desde migraciones EF. DTOs y mappers mantienen separadas las respuestas HTTP, entidades de persistencia y objetos de dominio.
- **Semillas de desarrollo:** los usuarios y productos de prueba se crean mediante endpoints de seed; la semilla de productos omite SKU/códigos existentes.
- **Pago:** no hay integración con una pasarela. La API crea órdenes y controla inventario; el método de pago de la interfaz es solo demostrativo.

## Estructura del proyecto

```text
prueba-bg-backend/
├── api/                                   # API ASP.NET Core
│   ├── Features/                          # Organización por feature/caso de uso
│   │   ├── Auth/                          # Autenticación y sesiones (JWT/refresh)
│   │   ├── Sales/                         # Productos, carrito y órdenes
│   │   ├── Health/                        # Endpoint de health check
│   │   └── Shared/                        # Persistencia, middleware y contratos comunes
│   │       ├── Application/
│   │       ├── Domain/
│   │       └── Infrastructure/
│   ├── Program.cs                         # Composición de la aplicación y pipeline HTTP
│   ├── appsettings.json                   # Configuración base
│   ├── appsettings.Development.json       # Configuración de desarrollo
│   ├── Dockerfile.dev                     # Imagen de desarrollo (dotnet watch)
│   └── api.csproj
├── docker/
│   └── postgres/initdb/
│       └── 01-init.sql                    # Esquema inicial de PostgreSQL
├── postman/                               # Colección y entorno local de Postman
├── screenshots/                           # Evidencias de Swagger
├── docs/                                  # Enunciado/material de la prueba
├── docker-compose.yml                     # Orquestación local (PostgreSQL + API)
├── .env.example                           # Variables usadas por Docker Compose
└── README.md
```

Cada feature en `api/Features/` sigue la separación `Application`, `Domain` e `Infrastructure`, alineada con la arquitectura descrita arriba.

## Requisitos por modo

| Modo | Requisitos |
| --- | --- |
| Desarrollo con Docker | Docker Desktop con Docker Compose; Node.js/npm si también ejecutarás Angular localmente. |
| Desarrollo sin Docker | .NET SDK 10 y PostgreSQL 16; Node.js/npm para Angular. |
| Ejecución Release | .NET 10 Runtime, PostgreSQL accesible, variables de entorno/secretos y un origen frontend permitido por CORS. Node.js/npm solo se necesitan para compilar Angular. |

## 1. Desarrollo con Docker Compose

1. Crea un archivo `.env` a partir de `.env.example` y define las credenciales de PostgreSQL que usará Docker Compose:

   ```env
   DB_USER=postgres
   DB_PASSWORD=<tu_contraseña>
   DB_DATABASE=main_db
   ```

2. Desde `prueba-bg-backend/`, construye y levanta los servicios:

   ```bash
   docker compose up -d --build
   ```

   Opcional: para seguir el arranque del backend o revisar el estado de los contenedores, usa:

   ```bash
   docker compose logs -f backend
   docker compose ps
   ```

URLs locales:

| Servicio | URL |
| --- | --- |
| API y Swagger | `http://localhost:5000/` |
| Swagger JSON | `http://localhost:5000/swagger/v1/swagger.json` |
| PostgreSQL | `localhost:5442` |

La base de datos se inicializa la primera vez que se crea el volumen, usando `docker/postgres/initdb/01-init.sql`. El esquema se administra con SQL; no se usan migraciones de EF Core.

> `docker compose down -v` elimina el volumen y todos los datos locales.

Para ejecutar la aplicación completa, primero carga los datos de prueba (ver **Inicializar datos de prueba**) y luego inicia el frontend con Angular siguiendo `../frontend-user-portal/README.md`.

## 2. Desarrollo local sin Docker

1. Inicia PostgreSQL y ejecuta `docker/postgres/initdb/01-init.sql` si la base aún no tiene el esquema.
2. Desde `prueba-bg-backend/api/`, configura una conexión local. Por ejemplo (PowerShell):

```powershell
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5442;Database=main_db;Username=postgres;Password=postgres'
dotnet run
```

El perfil de `launchSettings.json` usa `http://localhost:5206`. Si ejecutas el backend con ese perfil, asegúrate de que el frontend apunte a `http://localhost:5206/api/` (o configura la API para escuchar en `5000`, que es el puerto esperado por defecto por el frontend).

## 3. Ejecución sin servidores de desarrollo (Release)

Este flujo no usa `dotnet watch`, `ng serve` ni los Dockerfiles `.dev`. Requiere PostgreSQL disponible y el runtime de .NET 10 en el servidor. La base debe tener el esquema de `docker/postgres/initdb/01-init.sql`, aplicado una sola vez.

1. Configura secretos y conexión mediante variables de entorno. No reutilices la clave JWT de ejemplo de `appsettings.json`:

   ```text
   ASPNETCORE_ENVIRONMENT=Production
   ASPNETCORE_URLS=http://0.0.0.0:8080
   ConnectionStrings__DefaultConnection=Host=<db-host>;Port=5432;Database=<db>;Username=<user>;Password=<secret>
   Jwt__Key=<secret-de-al-menos-32-caracteres>
   Jwt__Issuer=<issuer>
   Jwt__Audience=<audience>
   Jwt__ExpiryMinutes=60
   ```

2. Desde `prueba-bg-backend/api/`, publica y ejecuta:

   ```bash
   dotnet restore
   dotnet publish api.csproj -c Release -o ./publish
   dotnet ./publish/api.dll --urls http://0.0.0.0:8080
   ```

3. Publica la API detrás de HTTPS (por ejemplo, con un reverse proxy) y verifica `https://<api-host>/api/health`. Swagger solo se habilita cuando `ASPNETCORE_ENVIRONMENT=Development`.

**Antes de conectarla a un frontend desplegado**, actualiza la allowlist CORS en `api/Program.cs`: actualmente solo contempla `http://localhost:4200` y `http://localhost:4201`. Además, las rutas `POST /api/seed/usuarios` y `POST /api/seed/productos` son públicas en el código actual; no las expongas en producción sin restringirlas o protegerlas.

## Inicializar datos de prueba

Con la API levantada, ejecuta estas peticiones desde Swagger o Postman:

```http
POST /api/seed/usuarios
POST /api/seed/productos
```

`POST /api/seed/productos` es idempotente para la semilla estándar: crea los códigos/SKU `PROD-0001` a `PROD-0020` que falten y omite los ya existentes. Una repetición no agrega duplicados. `CreatedCount` indica cuántos productos se añadieron en esa ejecución.

Usuarios de desarrollo:

| Correo | Contraseña |
| --- | --- |
| `admin@carrito.com` | `Admin123!` |
| `juan@carrito.com` | `User123!` |
| `maria@carrito.com` | `User123!` |

Los endpoints de seed son públicos para facilitar el ejercicio local.

## Endpoints

Salvo login, refresh, health y seed, los endpoints requieren `Authorization: Bearer <accessToken>`.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/api/auth/login` | Valida credenciales y devuelve JWT y refresh token. |
| `POST` | `/api/auth/refresh` | Renueva tokens. |
| `POST` | `/api/auth/revoke` | Revoca una sesión. |
| `POST` | `/api/auth/revoke-all` | Revoca las sesiones del usuario. |
| `GET` | `/api/products?nombre=&codigo=&categoria=` | Lista y filtra productos. |
| `GET` | `/api/products/{id}` | Consulta un producto por UUID. |
| `GET` | `/api/cart` | Obtiene el carrito autenticado. |
| `POST` | `/api/cart/items` | Agrega un artículo y valida stock. |
| `PUT` | `/api/cart/items/{productId}` | Actualiza cantidad y valida stock. |
| `DELETE` | `/api/cart/items/{productId}` | Quita un artículo. |
| `DELETE` | `/api/cart` | Vacía el carrito. |
| `POST` | `/api/orders` | Crea una orden a partir del carrito, descuenta stock y vacía el carrito. No requiere body. |
| `GET` | `/api/orders` | Lista las órdenes del usuario. |
| `GET` | `/api/orders/{serialId}` | Devuelve el detalle de una orden con sus artículos. |
| `GET` | `/api/health` | Comprueba el estado de la API y la conexión a la base. |

## Evidencia de Swagger

Capturas del Swagger local después de levantar la API:

### Endpoints disponibles

![Resumen de endpoints de Swagger](screenshots/swagger-endpoints.png)

### Seed de usuarios

![Respuesta del seed de usuarios](screenshots/swagger-seed.component.png)

### Health check de la base de datos

![Respuesta del health check](screenshots/swagger-health-component.png)

## Notas adicionales

- **CORS:** la API permite por defecto `http://localhost:4200` (Angular local) y `http://localhost:4201` (frontend en Docker). Si usas otro origen, actualiza la política en `api/Program.cs` antes de desplegar.
- **Docker/entorno local:** los Dockerfiles y el Compose incluidos son para desarrollo (`dotnet watch` y `ng serve`), no son imágenes de Release.

## Postman

Importa `postman/CarritoCompras.postman_collection.json` y `postman/CarritoCompras.local.postman_environment.json`. Usa el orden de flujo: seed usuarios y productos, login, listar productos, agregar al carrito, crear orden y consultar su detalle. La colección guarda el token, el primer `productId` y el `orderSerialId` de la orden creada.

## Compilar

Desde `prueba-bg-backend/api/`:

```bash
dotnet restore
dotnet build
```
