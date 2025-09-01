using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Data;

public class HomeController : Controller
{
    private readonly DatosDbContext _context;

    public HomeController(DatosDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalClientes = _context.Clientes.Count();
        ViewBag.TotalVehiculos = _context.Vehiculos.Count();
        ViewBag.TotalMecanicos = _context.Mecanicos.Count();
        ViewBag.TotalOrdenes = _context.OrdenesTrabajo.Count();

        return View();
    }
}

