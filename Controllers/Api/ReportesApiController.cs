using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly IEcommerceService _service;

    public ReportesApiController(IEcommerceService service) => _service = service;

    // GET /api/reportes/resumen-ecommerce
    [HttpGet("resumen-ecommerce")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resumen = await _service.ObtenerResumenEcommerceAsync();
        return Ok(resumen);
    }
}
