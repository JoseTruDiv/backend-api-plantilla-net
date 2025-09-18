using Microsoft.EntityFrameworkCore;
using ProyectoBackend.ProductoModel.Model;
using ProyectoBackend.ProductoConfig.Conf;
namespace ProyectoBackend.Data.Tienda;

public class TiendaDbContext : DbContext
{
    public TiendaDbContext(DbContextOptions<TiendaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ProductoConfiguracion());
    }
}