using PideYaMenu.Models;

namespace PideYaMenu.Services;

public class ProductoService : IProductoService
{
    private readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Café Americano", Precio = 15.00m, Activo = true },
        new Producto { Id = 2, Nombre = "Sándwich de Pollo", Precio = 28.00m, Activo = true },
        new Producto { Id = 3, Nombre = "Licuado de Fresa", Precio = 18.00m, Activo = false },
        new Producto { Id = 4, Nombre = "Empanada de Queso", Precio = 12.00m, Activo = true }
    };

    public List<Producto> ObtenerTodos() => _productos;

    public List<Producto> ObtenerActivos() =>
        _productos.Where(p => p.Activo).ToList();

    public void CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
        {
            producto.Activo = !producto.Activo;
        }
    }
}