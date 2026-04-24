namespace Proyecto_PrograAvanzadaWeb.Models
{
    public class CatalogoIndexViewModel
    {
        public IEnumerable<MaterialLibroViewModel> Materiales { get; set; }
                    = Enumerable.Empty<MaterialLibroViewModel>();

        public IEnumerable<CategoriaViewModel> Categorias { get; set; }
            = Enumerable.Empty<CategoriaViewModel>();

        public IEnumerable<EstadoViewModel> Estados { get; set; }
            = Enumerable.Empty<EstadoViewModel>();

        public int? FiltroEstadoId { get; set; }
        public int? FiltroCategoriaId { get; set; }

        public RegistrarMaterialViewModel FormRegistrar { get; set; }
            = new RegistrarMaterialViewModel();

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }
    }
}
