using Microsoft.AspNetCore.Mvc;
using PideYaMenu.Services;

namespace PideYaMenu.Controllers;

public class MenuController : Controller
{
    private readonly IProductoService _productoService;

    public MenuController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var productosActivos = _productoService.ObtenerActivos();
        return View(productosActivos);
    }
}