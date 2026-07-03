using System.ComponentModel.DataAnnotations;

namespace EC.Models
{
    public class Asistencia
    {
        [Key]
        public int Id { get; set; }   // PK

        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Estado { get; set; } = "Presente"; // Presente, Ausente, Justificado

        // Relación con Estudiantes
        public int IdEstudiante { get; set; }   // FK
        public Estudiantes Estudiantes { get; set; }   // navegación
    }
}
