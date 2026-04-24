using API_Proyecto_PrograAvanzadaWeb.DTOs;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public interface IMaterialPrestamoRepository
    {

        Task<MaterialPrestamoDTO> SolicitarPrestamoAsync(SolicitarPrestamoDTO dto);


        Task<bool> AprobarPrestamoAsync(AprobarPrestamoDTO dto);

        Task<IEnumerable<MaterialPrestamoDTO>> ObtenerPrestamosPorUsuarioAsync(int usuarioId);
        Task<IEnumerable<MaterialPrestamoDTO>> ObtenerTodosPrestamoAsync(int? estadoId);

        Task<bool> RegistrarDevolucionAsync(RegistrarDevolucionDTO dto);
    }
}