namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class RegistrarDevolucionDTO
    {
        public int Material_Prestamo_ID { get; set; }
        public string EstadoResultante { get; set; } = string.Empty; // Disponible | Dañado | Perdido
    }
}