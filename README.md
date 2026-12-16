# Actividad7-EcommerceApi

API RESTful desarrollada en **.NET 9** con **Entity Framework Core** y **PostgreSQL (Npgsql)** bajo arquitectura en capas (`Models`, `DTOs`, `Interfaces`, `Repositories`, `Services` y `Controllers/Api`).

## Endpoints principales
- `GET /api/productos/buscar`: Búsqueda y filtrado dinámico con proyección a DTO.
- `POST /api/pedidos`: Procesamiento transaccional de pedidos con descuento atómico de stock.
- `GET /api/reportes/resumen-ecommerce`: Reporte agregado de ventas, Top 3 de productos y alertas de stock crítico.

## Ejecución local
1. Configurar la cadena de conexión a PostgreSQL (`EcommerceDb`) en `appsettings.json` o variables de entorno.
2. Aplicar migraciones: `dotnet ef database update`.
3. Iniciar la API: `dotnet run` (Swagger disponible en `http://localhost:5009`).