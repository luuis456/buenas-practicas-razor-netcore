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


        // Aquí guardarías el clien
        
         /// se agrega una persona a la lista estatica y se regresa
         
        return Ok(new
        {
            success = true,
            message = "Cliente guardado correctamente."
        });
    }
    
    
    // [HttpGet]
    // public IActionResult ObtenerPersonas()
    // {
    //     var personas = GenerarPersonas().Personas
    //         .AsNoTracking()
    //         .Select(x => new
    //         {
    //             x.Id,
    //             x.Nombre,
    //             x.Apellido,
    //             x.Telefono,
    //             x.Edad
    //         })
    //         .ToList();
    //
    //     return Json(new
    //     {
    //         data = personas
    //     });
    //     
    //     
    //     // const tablaPersonas = $("#tablaPersonas").DataTable({
    //     //
    //     //     processing: true,
    //     //
    //     //     ajax: {
    //     //         url: "/Personas/ObtenerPersonas",
    //     //         type: "GET"
    //     //     },
    //     //
    //     //     columns: [
    //     //     { data: "nombre" },
    //     //     { data: "apellido" },
    //     //     { data: "telefono" },
    //     //     { data: "edad" }
    //     //     ],
    //     //
    //     //     pageLength: 25
    //     //
    //     // });
    //     
    // }
    
    
    // generar 5000 mil personas
    [HttpGet]
    public IActionResult GenerarPersonas()
    {
        var personas = Enumerable.Range(1, 5000)
            .Select(i => new
            {
                id = i,
                nombre = $"Persona{i}",
                apellido = $"Apellido{i}",
                telefono = $"656555{i:0000}",
                edad = Random.Shared.Next(18, 80)
            })
            .ToList();

        return Json(new
        {
            data = personas
        });
        
        // const tablaPersonas = $("#tablaPersonas").DataTable({
        //
        //     processing: true,
        //
        //     ajax: {
        //         url: "/Personas/GenerarPersonas",
        //         type: "GET"
        //     },
        //
        //     columns: [
        //     { data: "nombre" },
        //     { data: "apellido" },
        //     { data: "telefono" },
        //     { data: "edad" }
        //     ],
        //
        //     pageLength: 25
        //
        // });
    }
    
    
    public IActionResult Privacy()
    {
        return View();
    }

 
}