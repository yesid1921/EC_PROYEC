using EC.Data; // si tu DbContext está aquí
using EC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace EC.Controllers
{
    public class AcudienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcudienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult padres()
        {
            return View();
        }

        public IActionResult Perfil()
        {
            var correo = User.Identity?.Name;

            if (string.IsNullOrEmpty(correo))
            {
                return RedirectToAction("Inicio", "Usuario");
            }

            var acudiente = _context.Acudientes
                .FirstOrDefault(a => a.Correo == correo);

            return View(acudiente);
        }

        [HttpPost]
        public IActionResult GuardarPerfil(Acudiente acudiente)
        {
            _context.Acudientes.Update(acudiente);
            _context.SaveChanges();

            return RedirectToAction("Perfil");
        }

        public IActionResult Notas() => View();
        public IActionResult Asistencia() => View();
        public IActionResult Estudiante() => View();
        public IActionResult Rendimiento() => View();
    }
}