using EcommerceApi.DTOs;

namespace EcommerceApi.Services;

public interface IEcommerceService
{
    Task<IEnumerable<ProductoCatalogoDto>> BuscarCatalogoAsync(
        int? categoriaId,
        decimal? precioMax,
        bool? soloDisponibles,
        string? termino);

    Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> CrearPedidoAsync(CrearPedidoDto dto);

    Task<ResumenEcommerceDto> ObtenerResumenEcommerceAsync();
}
