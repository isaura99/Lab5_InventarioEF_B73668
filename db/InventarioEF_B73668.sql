/* ==========================================================
   Script de creación de la base de datos InventarioEF_B73668
   Lab 5 - Catálogo de Productos con MVC y EF Core
   Motor: SQL Server (LocalDB)
   ========================================================== */

IF DB_ID(N'InventarioEF_B73668') IS NULL
BEGIN
    CREATE DATABASE InventarioEF_B73668;
END
GO

USE InventarioEF_B73668;
GO

IF OBJECT_ID(N'dbo.Productos', N'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.Productos;
END
GO

CREATE TABLE dbo.Productos
(
    Id            INT             IDENTITY(1,1) NOT NULL,
    Nombre        NVARCHAR(100)   NOT NULL,
    Precio        DECIMAL(18, 2)  NOT NULL,
    Categoria     NVARCHAR(50)    NOT NULL,
    Activo        BIT             NOT NULL CONSTRAINT DF_Productos_Activo DEFAULT (1),
    FechaIngreso  DATETIME2       NOT NULL CONSTRAINT DF_Productos_FechaIngreso DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Productos PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_Productos_Precio CHECK (Precio BETWEEN 1 AND 9999999)
);
GO

INSERT INTO dbo.Productos (Nombre, Precio, Categoria, Activo, FechaIngreso) VALUES
    (N'Laptop HP Pavilion',    450000.00, N'Electrónica', 1, SYSDATETIME()),
    (N'Mouse inalámbrico',      12500.00, N'Accesorios',  1, SYSDATETIME()),
    (N'Teclado mecánico',       38000.00, N'Accesorios',  1, SYSDATETIME());
GO

SELECT * FROM dbo.Productos;
GO
