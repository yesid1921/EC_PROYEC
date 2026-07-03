using Microsoft.AspNetCore.Mvc;

namespace EC.Controllers
{
    public class JuegosController : Controller
    {
        public IActionResult Index()
        {
            // Esto abre Views/Juegos/Index.cshtml
            return View();
        }

        public IActionResult Futbol()
        {
            // Esto abre Views/Juegos/Futbol.cshtml
            return View();
        }

        public IActionResult Aventura()
        {
            // Aquí le digo que abra la vista que está en Views/Juego/Index.cshtml
            return View("~/Views/Juego/Index.cshtml");
        }
    }
}
