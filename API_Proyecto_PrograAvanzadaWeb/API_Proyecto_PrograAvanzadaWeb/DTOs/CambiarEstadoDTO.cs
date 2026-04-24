using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class CambiarEstadoDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID del material no es válido.")]
        public int Material_Catalogo_ID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estado válido.")]
        public int Estado_ID { get; set; }
    }
}
