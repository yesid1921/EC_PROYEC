using EC.Data;
using EC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using DocumentFormat.OpenXml.Math;

namespace EC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult ListarFiltrado(string filtro)
        {
            filtro = (filtro ?? "").Trim().ToLower();

            var usuarios = _context.Usuarios
                .Where(u => string.IsNullOrEmpty(filtro) ||
                            (u.Nombres + " " + u.Apellidos).ToLower().Contains(filtro) ||
                            u.Correo.ToLower().Contains(filtro) ||
                            u.Rol.ToLower().Contains(filtro))
                .ToList();

            ViewData["FiltroActual"] = filtro;
            return View("Listar", usuarios); // usa la misma vista
        }



        [HttpPost]
        public IActionResult EliminarSeleccionados(string idsSeleccionados)
        {
            if (!string.IsNullOrEmpty(idsSeleccionados))
            {
                var ids = idsSeleccionados.Split(',').Select(int.Parse).ToList();
                var usuarios = _context.Usuarios.Where(u => ids.Contains(u.IdUsuario)).ToList();

                _context.Usuarios.RemoveRange(usuarios);
                _context.SaveChanges();

                TempData["Success"] = "✅ Usuarios eliminados correctamente";
            }
            else
            {
                TempData["Error"] = "❌ No se seleccionó ningún usuario";
            }

            return RedirectToAction("Listar");
        }



        [HttpPost]
        public IActionResult RegistrarAdmin(Usuarios nuevoUsuario)
        {
            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(nuevoUsuario);
                _context.SaveChanges();
                TempData["Success"] = "Usuario creado correctamente.";
                return RedirectToAction("Listar"); // ✅ aquí estaba el error
            }

            TempData["Error"] = "Error al crear el usuario.";
            return RedirectToAction("Listar");
        }




        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == id);
            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction("Listar");
            }

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();

            TempData["Success"] = "Usuario eliminado correctamente.";
            return RedirectToAction("Listar");
        }
        [HttpPost]
        public IActionResult Editar(int IdUsuario, string Nombres, string Apellidos, string Correo, string Rol)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(Nombres) ||
                string.IsNullOrWhiteSpace(Apellidos) ||
                string.IsNullOrWhiteSpace(Correo) ||
                string.IsNullOrWhiteSpace(Rol))
            {
                TempData["Error"] = "Todos los campos son obligatorios. El campo Apellidos es obligatorio.";
                return RedirectToAction("Listar");
            }

            var usuario = _context.Usuarios.Find(IdUsuario);
            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction("Listar");
            }

            usuario.Nombres = Nombres;
            usuario.Apellidos = Apellidos;
            usuario.Correo = Correo;
            usuario.Rol = Rol;

            _context.SaveChanges();

            TempData["Success"] = "Usuario actualizado correctamente.";
            return RedirectToAction("Listar");
        }




        // Mostrar formulario de registro público
        [HttpGet]
        public IActionResult Registrar()
        {
            return View("~/Views/Registro/Index.cshtml");
        }

        // Registrar desde formulario público
        [HttpPost]
        [ActionName("RegistrarPublico")]
        public IActionResult RegistrarPublico(string Email, string Password, string ConfirmarPassword, string Rol, string Nombres, string Apellidos)
        {


            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Password: {Password}");
            Console.WriteLine($"Rol: {Rol}");
            if (Password != ConfirmarPassword)
            {
                TempData["Error"] = "Las contraseñas no coinciden.";
                return View("~/Views/Registro/Index.cshtml");
            }

            var existe = _context.Usuarios.FirstOrDefault(u => u.Correo == Email);
            if (existe != null)
            {
                TempData["Error"] = "El correo ya está registrado.";
                return View("~/Views/Registro/Index.cshtml");
            }

            _context.Usuarios.Add(new Usuarios
            {
                Correo = Email,
                Contrasena = HashearContrasena(Password),
                Rol = Rol,
                Nombres = Nombres,
                Apellidos = Apellidos,
                FechaRegistro = DateTime.Now
            });

            _context.SaveChanges();

            TempData["Success"] = "Usuario registrado correctamente.";
            return RedirectToAction("Inicio", "Usuario");
        }
        // =========================
        // LISTAR USUARIOS
        // =========================
        [HttpGet]
        public IActionResult Listar()
        {
            var usuarios = _context.Usuarios.ToList();
            return View(usuarios);
        }

        // =========================
        // LOGIN
        // =========================
        [HttpGet]
        public IActionResult Inicio(string? rol = null)

        {
            ViewBag.RolSeleccionado = rol;
            return View("~/Views/Usuario/Inicio.cshtml");
        }
        [HttpPost]
        public async Task<IActionResult> Inicio(string Email, string Password)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => (u.Correo ?? "").ToLower() == (Email ?? "").ToLower());

            if (usuario == null || usuario.Contrasena != HashearContrasena(Password))
            {
                TempData["Error"] = "Correo o contraseña incorrectos.";
                return View("~/Views/Usuario/Inicio.cshtml");
            }

            HttpContext.Session.SetString("UsuarioEmail", usuario.Correo);
            HttpContext.Session.SetInt32("UsuarioId", usuario.IdUsuario);
            HttpContext.Session.SetString("Rol", usuario.Rol ?? "");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, usuario.Correo),
        new Claim(ClaimTypes.Role, usuario.Rol ?? ""),
        new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString())
    };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            HttpContext.Session.SetString("Nombre", usuario.Nombres ?? "");
            HttpContext.Session.SetString("Apellido", usuario.Apellidos ?? "");

            return RedirigirPorRol(usuario.Rol ?? "");
        }

        // =========================
        // LOGIN CON GOOGLE
        // =========================
        [HttpGet]
        public IActionResult IniciarConGoogle(string rol)
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("CallbackGoogle", "Usuario"),
                Items = { { "rol", rol } }
            };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        public async Task<IActionResult> CallbackGoogle()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

            if (!result.Succeeded)
                return RedirectToAction("Index", "Home");

            var email = result.Principal?.FindFirst(ClaimTypes.Email)?.Value;
            string? rolSeleccionado = "";
            result.Properties?.Items.TryGetValue("rol", out rolSeleccionado);
            rolSeleccionado ??= "";

            bool bdDisponible = false;
            try { bdDisponible = await _context.Database.CanConnectAsync(); }
            catch { }

            if (bdDisponible)
            {
                var usuario = _context.Usuarios
                    .FirstOrDefault(u => u.Correo == email && u.Rol == rolSeleccionado);

                if (usuario == null)
                {
                    TempData["Error"] = $"El correo {email ?? "desconocido"} no está registrado como {rolSeleccionado} en EduClick.";
                    return RedirectToAction("Index", "Home");
                }

                HttpContext.Session.SetString("UsuarioEmail", email ?? "");
                HttpContext.Session.SetString("UsuarioRol", rolSeleccionado);
                HttpContext.Session.SetInt32("UsuarioId", usuario.IdUsuario);
            }
            else
            {
                HttpContext.Session.SetString("UsuarioEmail", email ?? "");
                HttpContext.Session.SetString("UsuarioRol", rolSeleccionado);
            }

            return RedirigirPorRol(rolSeleccionado);
        }



        // =========================
        // RECUPERAR CONTRASEÑA
        // =========================
        [HttpGet]
        public IActionResult RecuperarContrasena()
        {
            return View("~/Views/Usuario/RecuperarContrasena.cshtml");
        }

        [HttpPost]
        public IActionResult RecuperarContrasena(string Email)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Correo == Email);
            if (usuario == null)
            {
                TempData["Error"] = "Ese correo no está registrado.";
                return View("~/Views/Usuario/RecuperarContrasena.cshtml");
            }

            string token = Guid.NewGuid().ToString();
            _context.PasswordResets.Add(new PasswordReset
            {
                Email = Email,
                Token = token,
                Expira = DateTime.Now.AddMinutes(30)
            });
            _context.SaveChanges();

            string? enlace = Url.Action("RestablecerContrasena", "Usuario",
                new { email = Email, token = token }, Request.Scheme);

            TempData["Success"] = "Haz clic en el siguiente enlace para cambiar la contraseña.";
            ViewBag.Enlace = enlace;
            return View("~/Views/Usuario/RecuperarContrasena.cshtml");
        }

        // =========================
        // RESTABLECER CONTRASEÑA
        // =========================
        [HttpGet]
        public IActionResult RestablecerContrasena(string email, string token)
        {
            var reset = _context.PasswordResets
                .FirstOrDefault(r => r.Email == email && r.Token == token && r.Expira > DateTime.Now);

            if (reset == null)
            {
                TempData["Error"] = "El enlace es inválido o expiró.";
                return RedirectToAction("RecuperarContrasena");
            }

            ViewBag.Email = email;
            ViewBag.Token = token;
            return View("~/Views/Usuario/RestablecerContrasena.cshtml");
        }

        [HttpPost]
        public IActionResult RestablecerContrasena(string Email, string Token, string NuevaPassword, string ConfirmarPassword)
        {
            if (NuevaPassword != ConfirmarPassword)
            {
                TempData["Error"] = "Las contraseñas no coinciden.";
                ViewBag.Email = Email;
                ViewBag.Token = Token;
                return View("~/Views/Usuario/RestablecerContrasena.cshtml");
            }

            var reset = _context.PasswordResets
                .FirstOrDefault(r => r.Email == Email && r.Token == Token && r.Expira > DateTime.Now);

            if (reset == null)
            {
                TempData["Error"] = "El enlace es inválido o expiró.";
                return RedirectToAction("RecuperarContrasena");
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Correo == Email);
            if (usuario != null)
            {
                usuario.Contrasena = HashearContrasena(NuevaPassword);
                _context.PasswordResets.Remove(reset);
                _context.SaveChanges();
            }

            TempData["Success"] = "Contraseña actualizada correctamente.";
            return RedirectToAction("Inicio");
        }

        // =========================
        // HASH
        // =========================
        private static string HashearContrasena(string contrasena)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
            byte[] hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // =========================
        // REDIRECCIÓN POR ROL
        // =========================
        private IActionResult RedirigirPorRol(string rol)
        {
            return rol switch
            {
                "Administrador" => RedirectToAction("admin", "Administrador"),
                "Rector" => RedirectToAction("RolRector", "Rector"),
                "Docente" => RedirectToAction("PanelDocente", "Docente"),
                "Acudiente" => RedirectToAction("Padres", "Acudiente"),
                "Estudiante" => RedirectToAction("Index", "Alumnos"),
                _ => RedirectToAction("Index", "Home")
            };




        }
    }


}