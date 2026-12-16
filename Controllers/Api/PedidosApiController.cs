using EcommerceApi.DTOs;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly IEcommerceService _service;

    public PedidosApiController(IEcommerceService service) => _service = service;

    // POST /api/pedidos
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (exito, error, codigoHttp, resultado) = await _service.CrearPedidoAsync(dto);

        if (!exito || resultado is null)
        {
            return StatusCode(codigoHttp, new
            {
                mensaje = error,
                codigo = codigoHttp
            });
        }

        return StatusCode(201, resultado);
    }
}
