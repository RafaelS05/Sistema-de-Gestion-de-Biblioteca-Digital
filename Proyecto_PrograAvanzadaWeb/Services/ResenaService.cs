using Proyecto_PrograAvanzadaWeb.Models;
using System.Text;
using System.Text.Json;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class ResenaService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public ResenaService(HttpClient httpClient) => _httpClient = httpClient;

        // RF-14: registra una reseña
        public async Task<(bool Exito, string Mensaje)> RegistrarResenaAsync(
            RegistrarResenaViewModel vm, int usuarioId)
        {
            var payload = new
            {
                calificacion = vm.Calificacion,
                comentario = vm.Comentario,
                usuario_ID = usuarioId,
                material_Catalogo_ID = vm.Material_Catalogo_ID
            };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await _httpClient.PostAsync("api/Resena/Registrar", content);
            var body = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
                return (true, "Reseña registrada. Quedará visible tras aprobación.");

            try
            {
                var err = JsonSerializer.Deserialize<Dictionary<string, string>>(body, _jsonOptions);
                return (false, err?["mensaje"] ?? "Error al registrar la reseña.");
            }
            catch { return (false, "Error al registrar la reseña."); }
        }

        // reseñas aprobadas
        public async Task<IEnumerable<ResenaViewModel>> ObtenerResenasPorMaterialAsync(int materialId)
        {
            var res = await _httpClient.GetAsync($"api/Resena/Material/{materialId}");
            if (!res.IsSuccessStatusCode) return Enumerable.Empty<ResenaViewModel>();
            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<ResenaViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<ResenaViewModel>();
        }

        // RF-15: reseñas pendientes
        public async Task<IEnumerable<ResenaViewModel>> ObtenerResenasPendientesAsync()
        {
            var res = await _httpClient.GetAsync("api/Resena/Pendientes");
            if (!res.IsSuccessStatusCode) return Enumerable.Empty<ResenaViewModel>();
            var json = await res.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<ResenaViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<ResenaViewModel>();
        }

        // RF-15: modera una reseña
        public async Task<(bool Exito, string Mensaje)> ModerarResenaAsync(int resenaId, int estadoId)
        {
            var payload = new { resena_ID = resenaId, estado_ID = estadoId };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = await _httpClient.PatchAsync("api/Resena/Moderar", content);
            var body = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
                return (true, estadoId == 1 ? "Reseña aprobada." : "Reseña rechazada.");

            try
            {
                var err = JsonSerializer.Deserialize<Dictionary<string, string>>(body, _jsonOptions);
                return (false, err?["mensaje"] ?? "Error al moderar.");
            }
            catch { return (false, "Error al moderar."); }
        }
    }
}
