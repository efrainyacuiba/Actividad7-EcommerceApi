using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasOne(p => p.Categoria)
                  .WithMany(c => c.Productos)
                  .HasForeignKey(p => p.CategoriaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasOne(d => d.Pedido)
                  .WithMany(p => p.Detalles)
                  .HasForeignKey(d => d.PedidoId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Producto)
                  .WithMany(p => p.DetallesPedido)
                  .HasForeignKey(d => d.ProductoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed inicial de categorías (dominio: Tienda / Abarrotes & Hogar)
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Abarrotes" },
            new Categoria { Id = 2, Nombre = "Bebidas" },
            new Categoria { Id = 3, Nombre = "Limpieza" }
        );

        // Seed inicial de productos (incluye stock crítico <= 5)
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Arroz Grano de Oro 1kg", Precio = 12.50m, Stock = 25, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Aceite Vegetal 900ml", Precio = 18.00m, Stock = 4, CategoriaId = 1 },
            new Producto { Id = 3, Nombre = "Fideo Tallarin 400g", Precio = 6.50m, Stock = 30, CategoriaId = 1 },
            new Producto { Id = 4, Nombre = "Agua Mineral 2L", Precio = 8.00m, Stock = 15, CategoriaId = 2 },
            new Producto { Id = 5, Nombre = "Jugo de Naranja 1L", Precio = 11.00m, Stock = 3, CategoriaId = 2 },
            new Producto { Id = 6, Nombre = "Detergente en Polvo 1kg", Precio = 22.00m, Stock = 12, CategoriaId = 3 }
        );
    }
}
