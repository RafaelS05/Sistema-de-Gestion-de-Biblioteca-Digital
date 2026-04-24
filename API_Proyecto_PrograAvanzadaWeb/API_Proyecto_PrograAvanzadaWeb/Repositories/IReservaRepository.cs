using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Models;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public interface IReservaRepository
    {
        // Registrar una nueva reserva para un socio
        Task<int> RegistrarReservaAsync(RegistrarReservaDTO dto);

        // Obtener las reservas de un socio específico
        Task<IEnumerable<ReservaDTO>> ObtenerReservasPorUsuarioAsync(int usuarioId, int? estadoId);

        // Obtener todas las reservas (para el administrador)
        Task<IEnumerable<ReservaDTO>> ObtenerTodasReservasAsync(int? estadoId);

        // Obtener el detalle de una reserva por su ID
        Task<ReservaDTO?> ObtenerReservaPorIdAsync(int reservaId);

        // Cambiar el estado de una reserva
        Task<bool> CambiarEstadoReservaAsync(CambiarEstadoReservaDTO dto);

        // Obtener reservas pendientes de un material (para notificaciones RF-13)
        Task<IEnumerable<ReservaDTO>> ObtenerReservasPendientesPorMaterialAsync(int materialCatalogoId);

        // Obtener estados válidos para reservas (para dropdowns)
        Task<IEnumerable<EstadoReserva>> ObtenerEstadosReservaAsync();
    }
}