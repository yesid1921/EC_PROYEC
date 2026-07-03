using System.ComponentModel.DataAnnotations;

namespace EC.Models.ViewModels
{
    public class SeleccionarEstudianteVM
    {
        [Required]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Contrasena { get; set; } = string.Empty;
    }
}


