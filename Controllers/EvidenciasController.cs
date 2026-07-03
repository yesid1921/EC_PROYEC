using EC.Data;
using EC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
 
namespace EC.Controllers
{
    public class EvidenciasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EvidenciasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // LISTAR EVIDENCIAS
        // =========================
        public IActionResult Index()
        {
            var evidencias = _context.Evidencias
                .Include(e => e.Estudiantes)
                .ToList();

            return View(evidencias);
        }

        // =========================
        // SUBIR ARCHIVO
        // =========================
        [HttpPost]
        public async Task<IActionResult> SubirArchivo(IFormFile archivo)
        {
            // Validar sesión
            int? idUsuario = HttpContext.Session.GetInt32("UsuarioId");
            if (idUsuario == null)
            {
                TempData["Error"] = "⚠️ No hay un estudiante autenticado.";
                return RedirectToAction("Index");
            }

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(e => e.IdUsuario == idUsuario.Value);

            if (estudiante == null)
            {
                TempData["Error"] = "⚠️ El estudiante no existe.";
                return RedirectToAction("Index");
            }

            int IdEstudiante = estudiante.IdEstudiante;

            // Validar archivo
            if (archivo == null || archivo.Length == 0)
            {
                TempData["Error"] = "⚠️ Seleccione un archivo.";
                return RedirectToAction("Index");
            }

            // Validar extensión permitida
            var extension = Path.GetExtension(archivo.FileName).ToLower();
            var permitidos = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".docx" };

            if (!permitidos.Contains(extension))
            {
                TempData["Error"] = "⚠️ Formato no permitido.";
                return RedirectToAction("Index");
            }

            // Guardar archivo en wwwroot/uploads
            string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string nombreArchivo = $"{Guid.NewGuid()}{extension}"; // nombre único
            string ruta = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(ruta, FileMode.Create))
            {
                await archivo.CopyToAsync(stream);
            }

            // Crear registro en BD
            var evidencia = new Evidencia
            {
                FechaEntrega = DateTime.Now,
                Estado = "Entregada", // coherente con la vista
                IdEstudiante = IdEstudiante,
                NombreArchivo = nombreArchivo
            };

            _context.Evidencias.Add(evidencia);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"✅ Archivo subido correctamente por {estudiante.Nombre}.";
            return RedirectToAction("Index");
        }

        // =========================
        // VISTA PARA CALIFICAR
        // =========================
        public IActionResult Calificar(int id)
        {
            var evidencia = _context.Evidencias
                .Include(e => e.Estudiantes)
                .FirstOrDefault(e => e.Id == id);

            if (evidencia == null)
                return NotFound();

            return View(evidencia);
        }

        // =========================
        // GUARDAR CALIFICACIÓN
        // =========================
        [HttpPost]
        public async Task<IActionResult> GuardarCalificacion(int id, decimal nota, string? observacion)
        {
            var evidencia = await _context.Evidencias.FindAsync(id);

            if (evidencia != null)
            {
                if (nota < 0 || nota > 5)
                {
                    TempData["Error"] = "⚠️ La nota debe estar entre 0 y 5.";
                    return RedirectToAction("Calificar", new { id });
                }

                evidencia.Nota = nota;
                evidencia.Observacion = observacion;
                evidencia.Estado = "Calificado";

                await _context.SaveChangesAsync();

                // Logros
                if (nota == 5.0m)
                {
                    await CrearLogro("Trabajo destacado", "Obtuvo la nota máxima en una evidencia", "fa-medal", evidencia.IdEstudiante);
                }

                int aprobadas = await _context.Evidencias
                    .CountAsync(e => e.IdEstudiante == evidencia.IdEstudiante && e.Nota >= 3);

                if (aprobadas >= 3)
                {
                    await CrearLogro("Constancia", "Ha entregado varias evidencias aprobadas seguidas", "fa-trophy", evidencia.IdEstudiante);
                }
            }

            return RedirectToAction("Index");
        }

        // =========================
        // CREAR LOGRO
        // =========================
        private async Task CrearLogro(string nombre, string descripcion, string icono, int idEstudiante)
        {
            bool existe = await _context.Logros
                .AnyAsync(l => l.IdEstudiante == idEstudiante && l.NombreLogro == nombre);

            if (!existe)
            {
                var logro = new Logro
                {
                    NombreLogro = nombre,
                    Descripcion = descripcion,
                    Icono = icono,
                    FechaObtencion = DateTime.Now,
                    IdEstudiante = idEstudiante
                };

                _context.Logros.Add(logro);
                await _context.SaveChangesAsync();
            }
        }
    }
}