namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class ReservaDTO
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
    }
}