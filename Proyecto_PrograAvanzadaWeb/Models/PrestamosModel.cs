using System.ComponentModel.DataAnnotations;

namespace Proyecto_PrograAvanzadaWeb.Models
{

    public class MaterialPrestamoModel
    {
        public int Material_Prestamo_ID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public int Usuario_ID { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int Material_Catalogo_ID { get; set; }
        public string TituloMaterial { get; set; } = string.Empty;
        public string CodigoMaterial { get; set; } = string.Empty;
        public string NombreAutor { get; set; } = string.Empty;
        public int Estado_ID { get; set; }
        public string NombreEstado { get; set; } = string.Empty;
    }


    public class PrestamosIndexViewModel
    {
        public IEnumerable<MaterialPrestamoModel> Prestamos { get; set; } = [];
        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }
    }


    public class SolicitarPrestamoViewModel
    {
        [Required(ErrorMessage = "Seleccioná un material.")]
        public int Material_Catalogo_ID { get; set; }
    }
}