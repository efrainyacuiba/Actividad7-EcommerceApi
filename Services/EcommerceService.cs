using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Services;

public class EcommerceService : IEcommerceService
{
    private readonly IProductoRepository _productoRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public EcommerceService(IProductoRepository productoRepository, IPedidoRepository pedidoRepository)
    {
        _productoRepository = productoRepository;
        _pedidoRepository = pedidoRepository;
    }

    public Task<IEnumerable<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino)
    {
        return _productoRepository.BuscarCatalogoAsync(categoriaId, precioMax, soloDisponibles, termino);
    }

    public Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> CrearPedidoAsync(CrearPedidoDto dto)
    {
        return _pedidoRepository.ProcesarPedidoAsync(dto);
    }

    public Task<ResumenEcommerceDto> ObtenerResumenEcommerceAsync()
    {
        return _pedidoRepository.ObtenerResumenAnaliticoAsync();
    }
}
