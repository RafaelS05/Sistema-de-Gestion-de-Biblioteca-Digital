namespace API_Proyecto_PrograAvanzadaWeb.Models
{
    public class MaterialImagen
    {
        public int Imagen_ID { get; set; }
        public string RutaImagen { get; set; } = string.Empty;
        public string NombreOriginal { get; set; } = string.Empty;
        public string FechaSubida { get; set; } = string.Empty;
        public int Material_Catalogo_ID { get; set; }
        public int Estado_ID { get; set; }
    }
}
