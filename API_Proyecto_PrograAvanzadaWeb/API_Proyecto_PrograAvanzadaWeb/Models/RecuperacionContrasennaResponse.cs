namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class RecuperacionContrasennaResponse
    {
        public int Recuperacion_ID { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime CaducaEn { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int Usuario_ID { get; set; }
        public int Estado_ID { get; set; }
    }
}