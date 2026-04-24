namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class UsuarioResponse
    {
        public int Usuario_ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contrasenna { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int Rol_ID { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        public int Estado_ID { get; set; }
        public string NombreEstado { get; set; } = string.Empty;
    }
}
