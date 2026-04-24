using System.ComponentModel.DataAnnotations;

namespace Proyecto_PrograAvanzadaWeb.Models
{
    // ─────────────────────────────────────────────────────────
    // ViewModel que representa una reserva individual
    // ─────────────────────────────────────────────────────────
    public class ReservaViewModel
    {
        public int Reserva_ID { get; set; }
        public int Material_Catalogo_ID { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public string NombreAutor { get; set; } = string.Empty;
        public int Usuario_ID { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string EmailUsuario { get; set; } = string.Empty;
        public DateTime FechaReserva { get; set; }
        public int Estado_ID { get; set; }
        public string NombreEstado { get; set; } = string.Empty;

        // Propiedades calculadas para el estilo visual (igual que en Catálogo)
        public string ColorEstado => NombreEstado switch
        {
            "Pendiente" => "warning",
            "Notificada" => "info",
            "Cancelada" => "danger",
            _ => "secondary"
        };

        public string IconoEstado => NombreEstado switch
        {
            "Pendiente" => "bi-clock-fill",
            "Notificada" => "bi-bell-fill",
            "Cancelada" => "bi-x-circle-fill",
            _ => "bi-question-circle"
        };
    }


    // ─────────────────────────────────────────────────────────
    // ViewModel del Index de Reservas
    // ─────────────────────────────────────────────────────────
    public class ReservaIndexViewModel
    {
        public IEnumerable<ReservaViewModel> Reservas { get; set; }
            = Enumerable.Empty<ReservaViewModel>();

        public IEnumerable<EstadoViewModel> Estados { get; set; }
            = Enumerable.Empty<EstadoViewModel>();

        public int? FiltroEstadoId { get; set; }

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }
    }


    // ─────────────────────────────────────────────────────────
    // ViewModel para registrar una nueva reserva desde el formulario
    // ─────────────────────────────────────────────────────────
    public class RegistrarReservaViewModel
    {
        [Required(ErrorMessage = "El material es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un material válido.")]
        public int Material_Catalogo_ID { get; set; }
    }
}