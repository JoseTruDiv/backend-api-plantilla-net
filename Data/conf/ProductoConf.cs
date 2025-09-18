using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProyectoBackend.ProductoModel.Model;

namespace ProyectoBackend.ProductoConfig.Conf;
public class ProductoConfiguracion : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.HasKey(e => e.id_producto);
        builder.Property(e => e.nombre).HasMaxLength(100).IsRequired();
        builder.Property(e => e.descripcion).HasMaxLength(100).IsRequired();
        builder.Property(e => e.precio).IsRequired();
        builder.Property(e => e.stock).IsRequired();
        builder.Property(e => e.fecha_creacion).IsRequired();
    }
}