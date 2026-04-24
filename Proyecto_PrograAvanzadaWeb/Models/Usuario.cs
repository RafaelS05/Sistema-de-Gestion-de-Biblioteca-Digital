namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class Usuario
    {
        public int Usuario_ID { get; set; }

        public string CorreoElectronico { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string Contrasenna { get; set; } = string.Empty;
    }
}