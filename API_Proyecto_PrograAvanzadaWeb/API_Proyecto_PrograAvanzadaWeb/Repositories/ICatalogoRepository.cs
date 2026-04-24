using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Models;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public interface ICatalogoRepository
    {
        // Obtener los materiales del catálogo
        Task<IEnumerable<MaterialLibroDTO>> ObtenerCatalogoAsync(int? estadoId);

        // Obtener el detalle de un material por su ID
        Task<MaterialLibroDTO?> ObtenerMaterialPorIdAsync(int materialCatalogoId);

        // Registrar un nuevo material en el catálogo
        Task<int> RegistrarMaterialAsync(RegistrarMaterialDTO dto);

        // Editar los datos de un material existente
        Task<bool> EditarMaterialAsync(EditarMaterialDTO dto);

        // Cambiar el estado de un material
        Task<bool> CambiarEstadoMaterialAsync(CambiarEstadoDTO dto);

        // Obtener lista de categorías activas para dropdowns
        Task<IEnumerable<CategoriaModel>> ObtenerCategoriasAsync();

        // Obtener lista de autores activos para dropdowns
        Task<IEnumerable<Autor>> ObtenerAutoresAsync();

        // Obtener lista de estados válidos para materiales
        Task<IEnumerable<EstadoMaterial>> ObtenerEstadosMaterialAsync();
    }
}
