-- Extensión para generar UUIDs en PostgreSQL
CREATE EXTENSION IF NOT EXISTS pgcrypto;

-- ============================================
-- Tabla Users (SerialId es el primero y se usa en relaciones)
-- ============================================
CREATE TABLE IF NOT EXISTS "Users" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "Email" VARCHAR(256) NOT NULL UNIQUE,
    "PasswordHash" VARCHAR(256) NOT NULL,
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Users_Email ON "Users" ("Email");

-- ============================================
-- Tabla Sessions (FK a Users.SerialId)
-- ============================================
CREATE TABLE IF NOT EXISTS "Sessions" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "UserId" INTEGER NOT NULL,
    "AccessToken" VARCHAR(2048) NOT NULL,
    "RefreshToken" VARCHAR(2048) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "ExpiresAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "IsRevoked" BOOLEAN NOT NULL DEFAULT FALSE,
    "RevokedAt" TIMESTAMP WITH TIME ZONE,
    CONSTRAINT "FK_Sessions_Users" FOREIGN KEY ("UserId") REFERENCES "Users" ("SerialId")
);

CREATE INDEX IF NOT EXISTS IX_Sessions_UserId ON "Sessions" ("UserId");
CREATE UNIQUE INDEX IF NOT EXISTS IX_Sessions_RefreshToken ON "Sessions" ("RefreshToken");

-- ============================================
-- Tabla Products
-- ============================================
CREATE TABLE IF NOT EXISTS "Products" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "Sku" VARCHAR(64) NOT NULL DEFAULT '',
    "Name" VARCHAR(256) NOT NULL,
    "Code" VARCHAR(64) NOT NULL UNIQUE,
    "Category" VARCHAR(128),
    "Description" TEXT,
    "Price" DECIMAL(18,2) NOT NULL,
    "Stock" INT NOT NULL DEFAULT 0,
    "Foto" VARCHAR(500),
    "IsActive" BOOLEAN NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Products_Sku ON "Products" ("Sku");
CREATE INDEX IF NOT EXISTS IX_Products_Category ON "Products" ("Category");
CREATE INDEX IF NOT EXISTS IX_Products_IsActive ON "Products" ("IsActive");

-- ============================================
-- Tabla Carts (carrito por usuario autenticado)
-- ============================================
CREATE TABLE IF NOT EXISTS "Carts" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "UserId" VARCHAR(256) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Carts_Id ON "Carts" ("Id");
CREATE INDEX IF NOT EXISTS IX_Carts_UserId ON "Carts" ("UserId");

-- ============================================
-- Tabla CartItems (FK a Carts.SerialId)
-- ============================================
CREATE TABLE IF NOT EXISTS "CartItems" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "CartSerialId" INTEGER NOT NULL,
    "ProductId" UUID NOT NULL,
    "ProductName" VARCHAR(200) NOT NULL,
    "Quantity" INT NOT NULL DEFAULT 1,
    "UnitPrice" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Subtotal" DECIMAL(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT "FK_CartItems_Carts" FOREIGN KEY ("CartSerialId") REFERENCES "Carts" ("SerialId") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_CartItems_CartSerialId ON "CartItems" ("CartSerialId");
CREATE INDEX IF NOT EXISTS IX_CartItems_ProductId ON "CartItems" ("ProductId");

-- ============================================
-- Tabla Orders
-- ============================================
CREATE TABLE IF NOT EXISTS "Orders" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "UserId" VARCHAR(256) NOT NULL,
    "OrderDate" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Status" VARCHAR(32) NOT NULL DEFAULT 'Pending',
    "Subtotal" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "DiscountAmount" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "TotalAmount" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Orders_Id ON "Orders" ("Id");
CREATE INDEX IF NOT EXISTS IX_Orders_UserId ON "Orders" ("UserId");

-- ============================================
-- Tabla OrderItems (FK a Orders.SerialId)
-- ============================================
CREATE TABLE IF NOT EXISTS "OrderItems" (
    "SerialId" SERIAL PRIMARY KEY,
    "Id" UUID DEFAULT gen_random_uuid(),
    "OrderSerialId" INTEGER NOT NULL,
    "ProductId" UUID NOT NULL,
    "ProductName" VARCHAR(200) NOT NULL,
    "Quantity" INT NOT NULL DEFAULT 1,
    "UnitPrice" DECIMAL(18,2) NOT NULL,
    "Subtotal" DECIMAL(18,2) NOT NULL,
    CONSTRAINT "FK_OrderItems_Orders" FOREIGN KEY ("OrderSerialId") REFERENCES "Orders" ("SerialId") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_OrderItems_OrderSerialId ON "OrderItems" ("OrderSerialId");
CREATE INDEX IF NOT EXISTS IX_OrderItems_ProductId ON "OrderItems" ("ProductId");
