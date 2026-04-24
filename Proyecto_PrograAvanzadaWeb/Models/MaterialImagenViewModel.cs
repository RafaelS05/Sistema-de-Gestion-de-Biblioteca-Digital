using System.Text.Json.Serialization;

namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class MaterialImagenViewModel
    {

        public int Imagen_ID { get; set; }
        public string RutaImagen { get; set; } = string.Empty;
        public string NombreOriginal { get; set; } = string.Empty;
        [JsonIgnore]
        public DateTime FechaSubida { get; set; }
        public int Material_Catalogo_ID { get; set; }
    }
}
