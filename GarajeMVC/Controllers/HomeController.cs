using System.Diagnostics;
using GarajeMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace GarajeMVC.Controllers
{
    public class HomeController : Controller
    {
       
         
        // declarar e instanciar miGaraje tipo Garage
       
        private Garage miGaraje = new Garage(
            numeroGaraje: 1,
            descripcion: "Yasandra Hernandez Maradiaga",
            capacidad: 10,
            espaciosOcupados: 0
        );

        public IActionResult Index()
        {
            //llamar ingresarAuto 3 veces
            miGaraje.ingresarAuto(new Auto(1, "Toyota", "ABC-2002"));
            miGaraje.ingresarAuto(new Auto(2, "Honda", "DEF-2011"));
            miGaraje.ingresarAuto(new Auto(3, "Ford", "GHI-2023"));

            // Pasar miGaraje como modelo a la vista
            return View(miGaraje);
        }



    }
}
