using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs;

// Servicio 1: Catálogo
public record ProductoCatalogoDto(
    int Id,
    string Nombre,
    decimal Precio,
    int Stock,
    string Categoria
);

// Servicio 2: Checkout
public record ItemPedidoRequestDto(
    [Required] int ProductoId,
    [Range(1, 1000)] int Cantidad
);

public record CrearPedidoDto(
    [Required, StringLength(100)] string ClienteNombre,
    [Required, EmailAddress, StringLength(120)] string ClienteEmail,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Items
);

public record PedidoConfirmadoDto(
    int PedidoId,
    DateTime Fecha,
    string Cliente,
    decimal Total,
    int TotalArticulos
);

// Servicio 3: Analítica e inventario crítico
public record TopProductoDto(
    int ProductoId,
    string Nombre,
    int CantidadVendida,
    decimal IngresoGenerado
);

public record StockCriticoDto(
    int ProductoId,
    string Nombre,
    int StockActual
);

public record ResumenEcommerceDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock
);
