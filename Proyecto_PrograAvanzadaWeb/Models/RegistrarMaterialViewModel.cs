using System.ComponentModel.DataAnnotations;

namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class RegistrarMaterialViewModel
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
        [Display(Name = "Cantidad Total")]
        public int CantidadTotal { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativa.")]
        [Display(Name = "Cantidad Disponible")]
        public int CantidadDisponible { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría.")]
        [Display(Name = "Categoría")]
        public int Categoria_ID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estado.")]
        [Display(Name = "Estado")]
        public int Estado_ID { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio.")]
        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        [Display(Name = "Autor")]
        public string NombreAutor { get; set; } = string.Empty;

        [Display(Name = "Imagen")]
        public IFormFile? Imagen { get; set; }

        public string? RutaImagen { get; set; }
    }
}
