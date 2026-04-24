using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class CambiarContrasennaRequest
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required]
        public string ContrasennaActual { get; set; } = string.Empty;

        [Required]
        public string NuevaContrasenna { get; set; } = string.Empty;
    }
}
