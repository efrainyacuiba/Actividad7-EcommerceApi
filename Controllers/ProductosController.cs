using EcommerceApi.Data;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Controllers;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IProductoRepository _productoRepository;

    public ProductosController(ApplicationDbContext context, IProductoRepository productoRepository)
    {
        _context = context;
        _productoRepository = productoRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        return View(productos);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarCategoriasAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto modelo)
    {
        ModelState.Remove(nameof(Producto.Categoria));
        ModelState.Remove(nameof(Producto.DetallesPedido));

        if (modelo.CategoriaId <= 0)
        {
            ModelState.AddModelError(nameof(Producto.CategoriaId), "Seleccione una categoría.");
        }

        if (ModelState.IsValid)
        {
            _context.Productos.Add(modelo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await CargarCategoriasAsync(modelo.CategoriaId);
        return View(modelo);
    }

    private async Task CargarCategoriasAsync(int? seleccionada = null)
    {
        var categorias = await _context.Categorias
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        ViewBag.Categorias = new SelectList(categorias, "Id", "Nombre", seleccionada);
    }
}
