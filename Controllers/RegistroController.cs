using System;
using System.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EC.Data;
using EC.Models;


namespace WebApplication1.Controllers
{
    public class RegistroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistroController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        public IActionResult Index()
        {
            return View();
        }

        // REGISTRAR
        [HttpPost]
        public IActionResult Registrar(string Nombres, string Apellidos, string Correo, string Contrasena, string ConfirmarContrasena, int IdRol)
        {
            if (string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Contrasena))
            {
                ViewBag.Error = "Debes llenar todos los campos";
                return View("Index");
            }

            if (Contrasena != ConfirmarContrasena)
            {
                ViewBag.Error = "Las contraseñas no coinciden";
                return View("Index");
            }

            // Traducción dinámica del rol
            string rolTexto = IdRol switch
            {
                1 => "Estudiante",
                2 => "Acudiente",
                3 => "Docente",
                4 => "Rector",
                5 => "Administrador",
                _ => "Desconocido"

            };

            var usuario = new Usuarios
            {
                Nombres = Nombres,
                Apellidos = Apellidos,
                Correo = Correo,
                Contrasena = Contrasena, // texto plano si quieres verla en SQL
                IdRol = IdRol,
                Rol = rolTexto,          // aquí llenas la columna Rol
                FechaRegistro = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            TempData["Mensaje"] = "Registro exitoso";
            return RedirectToAction("Login", "Usuario");
        }

        [HttpPost]
        public IActionResult EditarInline(int IdUsuario, string Nombres, string Apellidos, string Correo, int IdRol)
        {
            var usuario = _context.Usuarios.Find(IdUsuario);

            if (usuario == null)
            {
                return Json(new { success = false, message = "Usuario no encontrado" });
            }

            // Actualizar campos
            usuario.Nombres = Nombres;
            usuario.Apellidos = Apellidos;
            usuario.Correo = Correo;
            usuario.IdRol = IdRol;

            try
            {
                _context.Update(usuario);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // LISTAR
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _context.Usuarios.ToListAsync();
            return View(usuarios);
        }

        // ELIMINAR UNO
        [HttpPost]
        public IActionResult EliminarSeleccionado(int id)
        {
            try
            {
                var usuario = _context.Usuarios.Find(id);

                if (usuario == null)
                    return Json(new { success = false, message = "Usuario no encontrado" });

                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ELIMINAR VARIOS
        [HttpPost]
        public IActionResult EliminarSeleccionados(int[] ids)
        {
            try
            {
                var usuarios = _context.Usuarios
                                       .Where(u => ids.Contains(u.IdUsuario))
                                       .ToList();

                if (usuarios.Count == 0)
                    return Json(new { success = false, message = "No se encontraron usuarios" });

                _context.Usuarios.RemoveRange(usuarios);
                _context.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
