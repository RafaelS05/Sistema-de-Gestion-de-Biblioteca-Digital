namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class MaterialLibroDTO
    {
        public int Material_Catalogo_ID { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int CantidadTotal { get; set; }
        public int CantidadDisponible { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public int Autor_ID { get; set; }
        public string NombreAutor { get; set; } = string.Empty;
        public int Categoria_ID { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Estado_ID { get; set; }
        public string NombreEstado { get; set; } = string.Empty;
    }
}
