using Microsoft.EntityFrameworkCore;
using ProyectoBackend.Data.Tienda; // Importa tu DbContext

var builder = WebApplication.CreateBuilder(args);

// Agrega servicios al contenedor.
builder.Services.AddControllersWithViews();

// Configura el DbContext con la cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<TiendaDbContext>(options =>
{
    // Usa el proveedor de base de datos de tu elección (ejemplo con Pomelo para MySQL)
    options.UseMySql(connectionString,
        new MySqlServerVersion(new Version(8, 0, 36))
    );
});


var app = builder.Build();

// Configura el pipeline de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Para servir archivos estáticos (CSS, JS, imágenes)
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();