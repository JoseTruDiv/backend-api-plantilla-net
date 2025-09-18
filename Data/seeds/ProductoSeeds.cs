using ProyectoBackend.Data.Tienda;
using ProyectoBackend.ProductoModel.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ProyectoBackend.Seeds;

public static class ProductoSeeds
{
    public static async Task SeedDataAsync(IServiceProvider serviceProvider)
    {
        using (var scope = serviceProvider.CreateScope())
        {
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<TiendaDbContext>();

            await context.Database.MigrateAsync();

            if (!await context.Productos.AnyAsync())
            {
                Console.WriteLine("Sembrando productos...");
                await context.Productos.AddRangeAsync(
                    new Producto
                    {
                        nombre = "Laptop",
                        descripcion = "Laptop de 15 pulgadas",
                        precio = 1200.50,
                        stock = 50,
                        fecha_creacion = DateTime.Now
                    },
                    new Producto
                    {
                        nombre = "Teléfono móvil",
                        descripcion = "Smartphone con cámara de 50MP",
                        precio = 800.00,
                        stock = 150,
                        fecha_creacion = DateTime.Now
                    },
                    new Producto
                    {
                        nombre = "Teclado mecánico",
                        descripcion = "Teclado RGB con switches azules",
                        precio = 95.99,
                        stock = 200,
                        fecha_creacion = DateTime.Now
                    },
                    new Producto
                    {
                        nombre = "Mouse inalámbrico",
                        descripcion = "Mouse ergonómico para gaming",
                        precio = 45.00,
                        stock = 300,
                        fecha_creacion = DateTime.Now
                    }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("Productos sembrados.");
            }
            else
            {
                Console.WriteLine("Los productos ya existen en la base de datos.");
            }
        }
    }
}