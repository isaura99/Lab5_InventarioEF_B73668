using Inventario.DA.Data;
using Inventario.DA.Models;

namespace Inventario.DA.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _contexto;

    public ProductoRepository(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public IEnumerable<Producto> ObtenerTodos()
    {
        return _contexto.Productos
            .OrderByDescending(p => p.FechaIngreso)
            .ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _contexto.Productos.Find(id);
    }

    public void Agregar(Producto producto)
    {
        _contexto.Productos.Add(producto);
        _contexto.SaveChanges();
    }

    public void Actualizar(Producto producto)
    {
        _contexto.Productos.Update(producto);
        _contexto.SaveChanges();
    }

    public void Eliminar(int id)
    {
        var producto = _contexto.Productos.Find(id);
        if (producto is null)
        {
            return;
        }

        _contexto.Productos.Remove(producto);
        _contexto.SaveChanges();
    }
}
