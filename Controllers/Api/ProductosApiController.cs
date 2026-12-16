using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/productos")]
public class ProductosApiController : ControllerBase
{
    private readonly IEcommerceService _service;

    public ProductosApiController(IEcommerceService service) => _service = service;

    // GET /api/productos/buscar?categoriaId=1&precioMax=100&soloDisponibles=true&termino=arroz
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar(
        [FromQuery] int? categoriaId,
        [FromQuery] decimal? precioMax,
        [FromQuery] bool? soloDisponibles,
        [FromQuery] string? termino)
    {
        var resultado = await _service.BuscarCatalogoAsync(categoriaId, precioMax, soloDisponibles, termino);
        return Ok(resultado);
    }
}
