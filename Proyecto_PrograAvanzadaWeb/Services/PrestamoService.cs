using Proyecto_PrograAvanzadaWeb.Models;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class PrestamoService
    {
        private readonly HttpClient _http;

        public PrestamoService(HttpClient http)
        {
            _http = http;
        }


        // RF-09: Llama a POST /api/Prestamos/Solicitar
        public async Task<(bool exito, string mensaje)> SolicitarPrestamoAsync(
            int usuarioId, SolicitarPrestamoViewModel vm)
        {
            var payload = new
            {
                Usuario_ID = usuarioId,
                vm.Material_Catalogo_ID
            };

            var response = await _http.PostAsJsonAsync("api/Prestamos/Solicitar", payload);
            var body = await response.Content.ReadFromJsonAsync<ApiRespuesta>();

            return response.IsSuccessStatusCode
                ? (true, body?.Mensaje ?? "Solicitud registrada exitosamente.")
                : (false, body?.Mensaje ?? "No se pudo registrar la solicitud.");
        }


        // RF-10: Llama a PATCH /api/Prestamos/Aprobar
        public async Task<(bool exito, string mensaje)> AprobarPrestamoAsync(int prestamoId)
        {
            var payload = new { Material_Prestamo_ID = prestamoId };
            var response = await _http.PatchAsJsonAsync("api/Prestamos/Aprobar", payload);
            var body = await response.Content.ReadFromJsonAsync<ApiRespuesta>();

            return response.IsSuccessStatusCode
                ? (true, body?.Mensaje ?? "Préstamo aprobado exitosamente.")
                : (false, body?.Mensaje ?? "No se pudo aprobar el préstamo.");
        }


        // Préstamos de un socio específico
        public async Task<IEnumerable<MaterialPrestamoModel>> ObtenerPrestamosPorUsuarioAsync(
            int usuarioId)
        {
            var resultado = await _http.GetFromJsonAsync<IEnumerable<MaterialPrestamoModel>>(
                $"api/Prestamos/Usuario/{usuarioId}");
            return resultado ?? [];
        }


        // Todos los préstamos (admin)
        public async Task<IEnumerable<MaterialPrestamoModel>> ObtenerTodosPrestamoAsync(
            int? estadoId = null)
        {
            var url = estadoId.HasValue
                ? $"api/Prestamos?estadoId={estadoId}"
                : "api/Prestamos";

            var resultado = await _http.GetFromJsonAsync<IEnumerable<MaterialPrestamoModel>>(url);
            return resultado ?? [];
        }

        public async Task<(bool exito, string mensaje)> RegistrarDevolucionAsync(int prestamoId, string estadoResultante)
        {
            var payload = new
            {
                Material_Prestamo_ID = prestamoId,
                EstadoResultante = estadoResultante
            };

            var response = await _http.PatchAsJsonAsync("api/Prestamos/RegistrarDevolucion", payload);
            var body = await response.Content.ReadFromJsonAsync<ApiRespuesta>();

            return response.IsSuccessStatusCode
                ? (true, body?.Mensaje ?? "Devolución registrada exitosamente.")
                : (false, body?.Mensaje ?? "No se pudo registrar la devolución.");
        }


        private class ApiRespuesta
        {
            public string? Mensaje { get; set; }
        }
    }
}
