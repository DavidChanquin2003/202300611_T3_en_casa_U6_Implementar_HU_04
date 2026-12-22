using PideYaMenu.Models;

namespace PideYaMenu.Services;

public interface IProductoService
{
    List<Producto> ObtenerTodos();
    List<Producto> ObtenerActivos();
    void CambiarEstado(int id);
}