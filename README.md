# Carrito de Compras — Backend

API REST ASP.NET Core para el carrito de compras. Gestiona autenticación (login, refresh y revocación de sesiones) y estado de salud del servicio, con persistencia en PostgreSQL y documentación automática vía Swagger.

---

## Stack tecnológico

| Capa | Tecnología | Versión |
|------|-----------|---------|
| Lenguaje | C# | .NET 10 |
| Framework | ASP.NET Core Web API | net10.0 |
| Base de datos | PostgreSQL | 16 |
| ORM | Entity Framework Core + Npgsql | 9.0.0 |
| Autenticación | JWT Bearer + System.IdentityModel.Tokens.Jwt | 10.0.0 / 8.5.0 |
| Hash de contraseñas | BCrypt.Net-Next | 4.0.3 |
| Logging | Serilog (consola + archivo JSON rotativo) | 8.0.0 / 6.0.0 |
| Documentación | Swagger / OpenAPI (Swashbuckle) | 7.2.0 |
| Contenedores | Docker + Docker Compose | — |

---

## Arquitectura de carpetas

```
backend/
├── api/
│   ├── Features/
│   │   ├── Auth/          # Autenticación: login, refresh, revoke, seed de usuario
│   │   │   ├── Application/   # Use cases y servicios de aplicación
│   │   │   ├── Domain/        # Contratos, repositorios, servicios de dominio
│   │   │   └── Infrastructure/# Data sources, repositorios EF, adaptadores JWT/BCrypt
│   │   ├── Health/        # Endpoint de salud (/health)
│   │   │   ├── Application/
│   │   │   ├── Domain/
│   │   │   └── Infrastructure/
│   │   └── Shared/        # Compartido: contratos, persistencia, middleware, filtros
│   ├── Properties/
│   │   └── launchSettings.json   # Perfil local (http, localhost:5206)
│   ├── Dockerfile.dev     # Imagen de desarrollo (dotnet watch)
│   ├── Program.cs         # Punto de entrada, DI, Swagger, Serilog, EF Core
│   ├── appsettings.json   # Configuración base (conexión, JWT, Serilog)
│   └── appsettings.Development.json
├── docker/
│   └── postgres/
│       └── initdb/
│           └── 01-init.sql   # Script SQL que crea tablas y extensiones al iniciar Postgres
├── volumes/
│   └── postgres_data/      # Volumen persistente de datos de PostgreSQL
├── docs/
│   └── Prueba Tecnica Desarrollador NetCore Angular.pdf
├── docker-compose.yml      # Orquestación: postgres + backend
└── .env                    # Variables de entorno (DB_USER, DB_PASSWORD, DB_DATABASE)
```

La aplicación sigue una arquitectura por **features** con capas separadas (Application / Domain / Infrastructure), Repository + Unit of Work, y data sources para mantener el acceso a datos desacoplado.

---

## Requisitos previos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) (para ejecución local sin Docker)
- [Docker](https://www.docker.com/) y [Docker Compose](https://docs.docker.com/compose/) (forma recomendada)
- Opcional: cliente `psql` para conectar directamente a PostgreSQL

---

## Variables de entorno

El archivo `.env` en la raíz del backend define la configuración de la base de datos:

```env
DB_USER=postgres
DB_PASSWORD=postgres
DB_DATABASE=main_db
```

| Variable | Valor por defecto | Descripción |
|----------|-------------------|-------------|
| `DB_USER` | `postgres` | Usuario de PostgreSQL |
| `DB_PASSWORD` | `postgres` | Contraseña de PostgreSQL |
| `DB_DATABASE` | `main_db` | Nombre de la base de datos |

Estas variables se inyectan tanto al contenedor de PostgreSQL como al backend. Puedes editar `.env` antes de levantar los servicios.

---

## 1. Inicialización con Docker Compose (recomendado)

Desde la carpeta `backend`:

```bash
# 1. Revisa (o ajusta) el archivo .env con tus credenciales de Postgres
# 2. Levanta base de datos y backend
docker compose up -d --build

# 3. Verifica que los contenedores estén corriendo
docker compose ps

# 4. Consulta los logs si algo falla
docker compose logs -f backend
docker compose logs -f postgres
```

### Qué ocurre al levantar

- Se crea la red `carrito-compras-network`.
- Se inicia **PostgreSQL 16** en el puerto host `5442` → contenedor `5432`.
- Al arrancar Postgres por primera vez se ejecuta `docker/postgres/initdb/01-init.sql`, que crea la extensión `pgcrypto` y las tablas `Users` y `Sessions`.
- Se inicia el **backend** (imagen `mcr.microsoft.com/dotnet/sdk:10.0`) con `dotnet watch run` en `http://0.0.0.0:8080`, mapeado al host en el puerto `5000`.
- El backend espera a que PostgreSQL esté sano (`depends_on` con `condition: service_healthy`).

### Acceso

| Servicio | URL / Puerto |
|----------|--------------|
| API (Swagger) | `http://localhost:5000/` |
| Swagger JSON | `http://localhost:5000/swagger/v1/swagger.json` |
| PostgreSQL | `localhost:5442` (usuario `postgres`, DB `main_db`) |

Para detener y limpiar:

```bash
docker compose down          # detiene y elimina contenedores y red
docker compose down -v       # además borra los volúmenes (¡pierdes los datos de Postgres!)
```

---

## 2. Inicialización local (sin Docker)

Si prefieres ejecutar el backend directamente en tu máquina:

### A. Preparar PostgreSQL

1. Instala y ejecuta PostgreSQL localmente.
2. Crea la base de datos y usuario según tu `.env`:

```sql
CREATE USER postgres WITH PASSWORD 'postgres';
CREATE DATABASE main_db OWNER postgres;
```

3. (Opcional) Ejecuta el script de inicialización para crear las tablas:

```bash
psql -U postgres -d main_db -f docker/postgres/initdb/01-init.sql
```

### B. Ejecutar la API

Desde la carpeta `api/`:

```bash
# Restaura paquetes NuGet
dotnet restore

# Ejecuta la aplicación (entorno Development)
dotnet run
```

La aplicación estará disponible en `http://localhost:5206` (según `launchSettings.json`) o en la URL que indiques con `--urls`.

> **Nota:** la cadena de conexión por defecto apunta a `Host=localhost;Port=5442;...`. Si usas PostgreSQL local en el puerto estándar `5432`, ajusta `ConnectionStrings:DefaultConnection` en `appsettings.json` o define la variable de entorno correspondiente.

---

## 3. Cómo se inicializan la base de datos y los servicios

### Base de datos

El esquema no se genera con migraciones de EF Core (`dotnet ef migrations`). En su lugar, se inicializa mediante el script SQL:

`docker/postgres/initdb/01-init.sql`

Este script se monta en `/docker-entrypoint-initdb.d` dentro del contenedor de PostgreSQL y se ejecuta automáticamente la primera vez que se crea el volumen de datos. Incluye:

- Extensión `pgcrypto` (para `gen_random_uuid()`).
- Tabla `"Users"`: `Id` (UUID PK), `Email` (único), `PasswordHash`, `IsActive`, `CreatedAt`, `UpdatedAt`.
- Tabla `"Sessions"`: `Id` (UUID PK), `UserId` (FK → Users), `AccessToken`, `RefreshToken` (único), `CreatedAt`, `ExpiresAt`, `IsRevoked`, `RevokedAt`.
- Índices únicos y de búsqueda en `Email`, `UserId` y `RefreshToken`.

Los datos persisten en el volumen `./volumes/postgres_data` montado en `/var/lib/postgresql/data`.

### Servicios

El archivo `docker-compose.yml` define dos servicios:

| Servicio | Imagen | Puerto host | Comando de arranque |
|----------|--------|-------------|---------------------|
| `postgres` | `postgres:16` | `5442:5432` | Entrypoint oficial de Postgres (incluye `initdb`) |
| `backend` | `mcr.microsoft.com/dotnet/sdk:10.0` | `5000:8080` | `dotnet watch run --no-restore --non-interactive --urls http://0.0.0.0:8080` |

Detalles de orquestación:

- **Red puente** `carrito-compras-network`: ambos servicios se comunican por nombre de servicio (`postgres` como host de la BD).
- **Healthcheck**: Postgres se considera listo cuando `pg_isready` y una consulta `SELECT 1` responden correctamente.
- **`depends_on` con `condition: service_healthy`**: el backend no arranca hasta que Postgres esté sano.
- **Volúmenes de caché**: `api_bin` y `api_obj` evitan recompilaciones innecesarias en `dotnet watch`.
- **Variable `DOTNET_USE_POLLING_FILE_WATCHER=1`**: permite que `dotnet watch` detecte cambios de código a través de volúmenes montados en Docker (útil en Windows/Mac).

---

## 4. Comandos útiles

### Docker Compose

```bash
docker compose up -d --build     # Construye y levanta todo en segundo plano
docker compose ps                # Estado de los contenedores
docker compose logs -f           # Logs en tiempo real de todos los servicios
docker compose logs -f backend   # Solo logs del backend
docker compose logs -f postgres  # Solo logs de Postgres
docker compose down              # Detiene y elimina contenedores y red
docker compose down -v           # Detiene y borra volúmenes (datos de Postgres se pierden)
docker compose restart backend   # Reinicia solo el backend
```

### .NET (ejecución local)

```bash
dotnet restore                   # Restaura paquetes NuGet
dotnet build                     # Compila el proyecto
dotnet run                       # Ejecuta la API
dotnet watch run                 # Ejecuta con recarga automática ante cambios
dotnet build -c Release          # Compila en modo Release
```

---

## 5. Notas importantes

- **Autenticación:** el filtro JWT no se aplica globalmente. Cada controlador/ruta decide si requiere autenticación mediante `[Authorize]`.
- **JWT:** la clave secreta, emisor (`carrito-compras-api`), audiencia (`carrito-compras-client`) y expiración (60 minutos) se configuran en `appsettings.json` bajo la sección `Jwt`.
- **Logging:** Serilog escribe en consola y en archivos rotativos diarios bajo `logs/log-<fecha>.txt` con formato JSON, reteniendo los últimos 7 días.
- **Swagger:** disponible en la raíz `/` solo en entorno Development, con comentarios XML incluidos para documentar los endpoints.
- **URLs en minúsculas:** la API está configurada con `LowercaseUrls = true`, por lo que las rutas y Swagger usan paths en minúscula.
- **Sin migraciones EF:** si necesitas modificar el esquema, edita `docker/postgres/initdb/01-init.sql` y reinicia el volumen de Postgres (`docker compose down -v` y vuelve a levantar).

---

## 6. Endpoints principales (referencia rápida)

| Método | Ruta | Descripción | Autenticación |
|--------|------|-------------|---------------|
| GET | `/health` | Estado de salud de la API | No |
| POST | `/api/auth/login` | Inicia sesión y devuelve access/refresh token | No |
| POST | `/api/auth/refresh` | Renueva el access token usando el refresh token | No |
| POST | `/api/auth/revoke` | Revoca una sesión | Sí |
| POST | `/api/auth/revoke-all` | Revoca todas las sesiones de un usuario | Sí |

> Los paths exactos pueden variar según los controladores definidos en `api/Features/Auth/`. Consulta Swagger en `http://localhost:5000/` para la lista completa y actualizada.
