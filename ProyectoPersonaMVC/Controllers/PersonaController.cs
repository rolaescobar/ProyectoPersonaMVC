using Microsoft.AspNetCore.Mvc;
using ProyectoPersonaMVC.Models;

namespace ProyectoPersonaMVC.Controllers
{
    public class PersonaController : Controller
    {
        public IActionResult Index()
        {
            Alumno alumno  = new Alumno { Nombre = "Carlos", Edad = 20, Carnet = "A1234" };

            Empleado empleado = new Empleado { Nombre = "Ana", Edad = 21, Puesto = "Analista de sistemas" };

            ViewBag.Alumno = alumno;
            ViewBag.Empleado = empleado;

            return View();
        }
    }
}
