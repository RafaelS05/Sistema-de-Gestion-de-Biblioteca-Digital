namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class ResenaViewModel
    {
        public int Resena_ID { get; set; }
        public int Calificacion { get; set; }
        public string Comentario { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public int Usuario_ID { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public int Material_Catalogo_ID { get; set; }
        public string? TituloMaterial { get; set; }
        public int Estado_ID { get; set; }
        public string NombreEstado { get; set; } = string.Empty;

        public string Estrellas
        {
            get
            {
                var html = "";
                for (int i = 1; i <= 5; i++)
                    html += i <= Calificacion
                        ? "<i class='bi bi-star-fill text-warning'></i>"
                        : "<i class='bi bi-star text-secondary'></i>";
                return html;
            }
        }
    }
}
