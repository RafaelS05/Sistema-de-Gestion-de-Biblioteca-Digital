using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class RegistrarReservaDTO
    {
        [Required(ErrorMessage = "El material es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un material válido.")]
        public int Material_Catalogo_ID { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe especificar un usuario válido.")]
        public int Usuario_ID { get; set; }
    }
}