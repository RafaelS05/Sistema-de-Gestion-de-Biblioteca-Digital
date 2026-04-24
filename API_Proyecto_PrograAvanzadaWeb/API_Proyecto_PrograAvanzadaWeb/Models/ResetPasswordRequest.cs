using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class ResetPasswordRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        public string NuevaContrasenna { get; set; } = string.Empty;
    }
}