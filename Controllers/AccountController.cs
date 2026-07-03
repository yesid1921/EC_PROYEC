using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using EC.Data;
using EC.Models;
using Microsoft.EntityFrameworkCore;

namespace EC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // LOGIN
        // =========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string correo, string contrasena)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Contrasena == contrasena);

            if (usuario == null)
            {
                TempData["Error"] = "⚠️ Credenciales inválidas.";
                return RedirectToAction("Login");
            }

            // Si es estudiante
            if (usuario.Rol == "Estudiante")
            {
                var estudiante = await _context.Estudiantes
                    .FirstOrDefaultAsync(e => e.IdUsuario == usuario.IdUsuario);

                if (estudiante != null)
                {
                    HttpContext.Session.SetInt32("IdEstudiante", estudiante.IdEstudiante);
                }
                else
                {
                    TempData["Error"] = "⚠️ No se encontró el estudiante asociado a este usuario.";
                    return RedirectToAction("Login");
                }
            }

            // Redirigir según rol
            return usuario.Rol switch
            {
                "Rector" => RedirectToAction("RolRector", "Rector"),
                "Docente" => RedirectToAction("Index", "Docente"),
                "Acudiente" => RedirectToAction("Padres", "Acudiente"),
                "Estudiante" => RedirectToAction("Index", "Evidencias"),
                _ => RedirectToAction("Index", "Home")
            };
        }


        // =========================
        // LOGOUT
        // =========================
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
