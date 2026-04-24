using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string CorreoElectronico { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Contrasenna { get; set; } = string.Empty;
    }
}