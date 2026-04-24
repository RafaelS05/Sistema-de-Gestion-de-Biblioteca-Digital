using System.ComponentModel.DataAnnotations;

namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class RegistrarResenaViewModel
    {
        [Range(1, 5, ErrorMessage = "Seleccioná una calificación.")]
        public int Calificacion { get; set; }
        [Required(ErrorMessage = "El comentario es obligatorio.")]
        [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        public string Comentario { get; set; } = string.Empty;
        public int Material_Catalogo_ID { get; set; }
    }
}
