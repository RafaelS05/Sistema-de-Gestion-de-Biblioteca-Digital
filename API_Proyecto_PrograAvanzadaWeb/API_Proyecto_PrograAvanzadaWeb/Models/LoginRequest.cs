using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string CorreoElectronico { get; set; } = string.Empty;

        [Required]
        public string Contrasenna { get; set; } = string.Empty;
    }
}