# Lab5 - Catálogo de Productos con MVC y EF Core

Aplicación ASP.NET Core MVC con patrón Repositorio y Entity Framework Core para gestionar un catálogo de productos (CRUD completo).

## Estructura

- `Inventario.DA/` — Capa de acceso a datos (modelo `Producto`, `AppDbContext`, `IProductoRepository`, `ProductoRepository`).
- `Lab5_InventarioEF_B73668/` — Aplicación web MVC (`ProductosController`, vistas Razor, configuración).
- `db/InventarioEF_B73668.sql` — Script SQL para crear la base de datos.

## Requisitos

- .NET 10 SDK
- SQL Server LocalDB (incluido con Visual Studio) o SQL Server

## Cadena de conexión

Definida en `Lab5_InventarioEF_B73668/appsettings.json`:

```
Server=(localdb)\\MSSQLLocalDB;Database=InventarioEF_B73668;Trusted_Connection=True;...
```

## Ejecución

```bash
dotnet run --project Lab5_InventarioEF_B73668
```

La base de datos se crea automáticamente al iniciar la app (`EnsureCreated`). Alternativamente puede ejecutarse el script `db/InventarioEF_B73668.sql`.

## Funcionalidades

- Listado de productos con columnas: Nombre, Precio, Categoría, Fecha de Ingreso y Estado.
- Creación con validación del lado servidor (`ModelState.IsValid`).
- Edición de Nombre, Precio, Categoría y Activo.
- Eliminación con página de confirmación.
- Validaciones con Data Annotations en español.
