using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class MaterialPrestamoDTO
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


    public class SolicitarPrestamoDTO
    {
        [Required]
        public int Usuario_ID { get; set; }

        [Required]
        public int Material_Catalogo_ID { get; set; }
    }


    public class AprobarPrestamoDTO
    {
        [Required]
        public int Material_Prestamo_ID { get; set; }

        public int? DiasLimite { get; set; }
    }
}