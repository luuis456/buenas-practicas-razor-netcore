using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EjercicioModal.Models;
using EjercicioModal.Models.ViewModels;

namespace EjercicioModal.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(ClienteViewModel cliente)
    {
        
        Console.WriteLine("Acede al modelo " + cliente.Nombre);  
        
        
        if (!ModelState.IsValid)
        {
            var errores = ModelState
                .Where(x => x.Value.Errors.Any())
                .ToDictionary(
                    x => x.Key,
                    x => x.Value.Errors
                        .Select(e => e.ErrorMessage)
                        .ToArray()
                );

            return BadRequest(new
            {
                success = false,
                errors = errores
            });
        }


        // Aquí guardarías el cliente
        // _context.Clientes.Add(...);
        // _context.SaveChanges();


        return Ok(new
        {
            success = true,
            message = "Cliente guardado correctamente."
        });
    }
    
    
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}