using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class RegistrarResenaDTO
    {
        [Range(1, 5, ErrorMessage = "La calificación debe ser entre 1 y 5.")]
        public int Calificacion { get; set; }

        [Required(ErrorMessage = "El comentario es obligatorio.")]
        [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        public string Comentario { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Usuario_ID { get; set; }

        [Range(1, int.MaxValue)]
        public int Material_Catalogo_ID { get; set; }
    }
}
