using Inventario.DA.Models;
using Inventario.DA.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab5_InventarioEF_B73668.Controllers;

public class ProductosController : Controller
{
    private readonly IProductoRepository _repositorio;

    public ProductosController(IProductoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productos = _repositorio.ObtenerTodos();
        return View(productos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Producto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Producto producto)
    {
        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        producto.FechaIngreso = DateTime.Now;
        _repositorio.Agregar(producto);
        TempData["Mensaje"] = $"Producto '{producto.Nombre}' agregado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var producto = _repositorio.ObtenerPorId(id);
        if (producto is null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(producto);
        }

        var existente = _repositorio.ObtenerPorId(id);
        if (existente is null)
        {
            return NotFound();
        }

        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Categoria = producto.Categoria;
        existente.Activo = producto.Activo;

        _repositorio.Actualizar(existente);
        TempData["Mensaje"] = $"Producto '{existente.Nombre}' actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var producto = _repositorio.ObtenerPorId(id);
        if (producto is null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var producto = _repositorio.ObtenerPorId(id);
        if (producto is null)
        {
            return NotFound();
        }

        _repositorio.Eliminar(id);
        TempData["Mensaje"] = $"Producto '{producto.Nombre}' eliminado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
