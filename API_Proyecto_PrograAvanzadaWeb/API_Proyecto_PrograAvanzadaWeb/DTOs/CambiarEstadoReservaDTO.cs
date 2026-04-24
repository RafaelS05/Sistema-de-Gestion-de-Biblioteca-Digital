using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class CambiarEstadoReservaDTO
    {
        [Required(ErrorMessage = "El ID de la reserva es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID de la reserva debe ser válido.")]
        public int Reserva_ID { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estado válido.")]
        public int Estado_ID { get; set; }
    }
}