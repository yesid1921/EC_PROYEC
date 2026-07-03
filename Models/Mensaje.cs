namespace EC.Models
{
    public class Mensaje
    {
        public int Id { get; set; }

        // Siempre tendrán un valor visible
        public string NombreCompleto { get; set; } = "Sin nombre";
        public string Correo { get; set; } = "Sin correo";
        public string Asunto { get; set; } = "Sin asunto";
        public string Contenido { get; set; } = "Sin contenido";

        public DateTime FechaEnvio { get; set; } = DateTime.Now;
        public bool Leido { get; set; } = false;
    }
}
