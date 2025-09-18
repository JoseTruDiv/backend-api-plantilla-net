namespace ProyectoBackend.ProductoModel.Model;

public class Producto
{
    public int id_producto { get; set; }
    public required string nombre { get; set; }
    public required string descripcion { get; set; }
    public double precio { get; set; }
    public int stock { get; set; }
    public required DateTime fecha_creacion { get; set; }

    public ICollection<Producto>? Productos { get; set; }
}