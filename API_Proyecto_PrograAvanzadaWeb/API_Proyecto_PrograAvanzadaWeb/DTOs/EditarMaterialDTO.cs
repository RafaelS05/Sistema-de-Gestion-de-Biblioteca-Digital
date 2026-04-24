using System.ComponentModel.DataAnnotations;

namespace API_Proyecto_PrograAvanzadaWeb.DTOs
{
    public class EditarMaterialDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID del material no es válido.")]
        public int Material_Catalogo_ID { get; set; }

        [Required(ErrorMessage = "El código del material es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código no puede superar 20 caracteres.")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(200, ErrorMessage = "El título no puede superar 200 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(1000, ErrorMessage = "La descripción no puede superar 1000 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad total debe ser mayor a 0.")]
        public int CantidadTotal { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad disponible no puede ser negativa.")]
        public int CantidadDisponible { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría.")]
        public int Categoria_ID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un estado.")]
        public int Estado_ID { get; set; }

        [Required(ErrorMessage = "El nombre del autor es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre del autor no puede superar 150 caracteres.")]
        public string NombreAutor { get; set; } = string.Empty;
    }
}
