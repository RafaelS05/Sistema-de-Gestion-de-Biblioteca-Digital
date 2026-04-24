using Proyecto_PrograAvanzadaWeb.Models;
using System.Text;
using System.Text.Json;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class ReservaService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ReservaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Registrar una nueva reserva (RF-12)
        public async Task<(bool Exito, string Mensaje)> RegistrarReservaAsync(int materialCatalogoId, int usuarioId)
        {
            var payload = new { Material_Catalogo_ID = materialCatalogoId, Usuario_ID = usuarioId };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var respuesta = await _httpClient.PostAsync("api/Reserva/Registrar", content);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Reserva registrada exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al registrar la reserva.");
            }
            catch { return (false, "Error al registrar la reserva."); }
        }

        // Obtener las reservas de un socio específico
        public async Task<IEnumerable<ReservaViewModel>> ObtenerReservasPorUsuarioAsync(int usuarioId, int? estadoId = null)
        {
            var url = estadoId.HasValue
                ? $"api/Reserva/MisReservas/{usuarioId}?estadoId={estadoId}"
                : $"api/Reserva/MisReservas/{usuarioId}";

            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return Enumerable.Empty<ReservaViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<ReservaViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<ReservaViewModel>();
        }

        // Obtener todas las reservas (administrador)
        public async Task<IEnumerable<ReservaViewModel>> ObtenerTodasReservasAsync(int? estadoId = null)
        {
            var url = estadoId.HasValue ? $"api/Reserva?estadoId={estadoId}" : "api/Reserva";
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return Enumerable.Empty<ReservaViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<ReservaViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<ReservaViewModel>();
        }

        // Cancelar una reserva (cambia el estado a "Cancelada")
        public async Task<(bool Exito, string Mensaje)> CambiarEstadoReservaAsync(int reservaId, int estadoId)
        {
            var payload = new { Reserva_ID = reservaId, Estado_ID = estadoId };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var respuesta = await _httpClient.PatchAsync("api/Reserva/CambiarEstado", content);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Estado de la reserva actualizado exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al cambiar el estado de la reserva.");
            }
            catch { return (false, "Error al cambiar el estado de la reserva."); }
        }

        // Notificar disponibilidad a socios con reservas pendientes (RF-13)
        public async Task<(bool Exito, string Mensaje)> NotificarDisponibilidadAsync(int materialCatalogoId)
        {
            var respuesta = await _httpClient.PostAsync(
                $"api/Reserva/NotificarDisponibilidad/{materialCatalogoId}",
                null
            );
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
            {
                try
                {
                    var resultado = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(cuerpo, _jsonOptions);
                    return (true, resultado?["mensaje"].GetString() ?? "Notificaciones enviadas.");
                }
                catch { return (true, "Notificaciones enviadas."); }
            }

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al enviar notificaciones.");
            }
            catch { return (false, "Error al enviar notificaciones."); }
        }

        // Obtener estados válidos para reservas (para dropdowns)
        public async Task<IEnumerable<EstadoViewModel>> ObtenerEstadosReservaAsync()
        {
            var respuesta = await _httpClient.GetAsync("api/Reserva/Estados");
            if (!respuesta.IsSuccessStatusCode) return Enumerable.Empty<EstadoViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<EstadoViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<EstadoViewModel>();
        }
    }
}