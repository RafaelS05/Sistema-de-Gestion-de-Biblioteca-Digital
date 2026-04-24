namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class MaterialLibroViewModel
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

        //ruta guardada en BD
        public string? ImagenRuta { get; set; }

        // URL que usa la vista
        public string ImagenUrl => !string.IsNullOrEmpty(ImagenRuta) ? ImagenRuta : "/Proyecto_PrograAvanzadaWeb/images";


        public string ColorEstado => NombreEstado switch
        {
            "Disponible" => "success",
            "Prestado" => "warning",
            "Dañado" => "danger",
            "Perdido" => "secondary",
            "Inactivo" => "dark",
            _ => "secondary"
        };

        public string IconoEstado => NombreEstado switch
        {
            "Disponible" => "bi-check-circle-fill",
            "Prestado" => "bi-clock-fill",
            "Dañado" => "bi-exclamation-triangle-fill",
            "Perdido" => "bi-x-circle-fill",
            "Inactivo" => "bi-slash-circle-fill",
            _ => "bi-question-circle-fill"
        };
    }
}
