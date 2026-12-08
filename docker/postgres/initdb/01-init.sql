-- Extensión para generar UUIDs en PostgreSQL
CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- Tabla Users (coincide con UserOrmEntity de EF Core - nombres con comillas para preservar PascalCase)
CREATE TABLE IF NOT EXISTS "Users" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Email" VARCHAR(256) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(256) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);

-- Índice único en Email (coincide con AppDbContext.OnModelCreating)
CREATE UNIQUE INDEX IF NOT EXISTS IX_Users_Email ON "Users" ("Email");

-- Tabla Sessions (coincide con SessionOrmEntity de EF Core - nombres con comillas para preservar PascalCase)
CREATE TABLE IF NOT EXISTS "Sessions" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "UserId" UUID NOT NULL,
    "AccessToken" VARCHAR(500) NOT NULL,
    "RefreshToken" VARCHAR(500) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "ExpiresAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "IsRevoked" BOOLEAN NOT NULL DEFAULT FALSE,
    "RevokedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_Sessions_Users" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id")
);

-- Índices (coincide con AppDbContext.OnModelCreating)
CREATE INDEX IF NOT EXISTS IX_Sessions_UserId ON "Sessions" ("UserId");
CREATE UNIQUE INDEX IF NOT EXISTS IX_Sessions_RefreshToken ON "Sessions" ("RefreshToken");
