using Proyecto_PrograAvanzadaWeb.Models;
using System.Text;
using System.Text.Json;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class CatalogoService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };
        public CatalogoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<MaterialLibroViewModel>> ObtenerCatalogoAsync(int? estadoId = null)
        {
            var url = estadoId.HasValue ? $"api/Catalogo?estadoId={estadoId}" : "api/Catalogo";
            var respuesta = await _httpClient.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
                return Enumerable.Empty<MaterialLibroViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<MaterialLibroViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<MaterialLibroViewModel>();
        }


        public async Task<MaterialLibroViewModel?> ObtenerMaterialPorIdAsync(int id)
        {
            var respuesta = await _httpClient.GetAsync($"api/Catalogo/{id}");
            if (!respuesta.IsSuccessStatusCode) return null;

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<MaterialLibroViewModel>(json, _jsonOptions);
        }

        public async Task<(bool Exito, string Mensaje)> RegistrarMaterialAsync(RegistrarMaterialViewModel vm)
        {
            var json = JsonSerializer.Serialize(vm);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PostAsync("api/Catalogo/Registrar", content);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Material registrado exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al registrar el material.");
            }
            catch { return (false, "Error al registrar el material."); }
        }

        public async Task<(bool Exito, string Mensaje)> EditarMaterialAsync(EditarMaterialViewModel vm)
        {
            var json = JsonSerializer.Serialize(vm);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PutAsync("api/Catalogo/Editar", content);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Material actualizado exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al editar el material.");
            }
            catch { return (false, "Error al editar el material."); }
        }

        public async Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(int materialId, int estadoId)
        {
            var payload = new { Material_Catalogo_ID = materialId, Estado_ID = estadoId };
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PatchAsync("api/Catalogo/CambiarEstado", content);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Estado actualizado exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al cambiar el estado.");
            }
            catch { return (false, "Error al cambiar el estado."); }
        }

        public async Task<IEnumerable<CategoriaViewModel>> ObtenerCategoriasAsync()
        {
            var respuesta = await _httpClient.GetAsync("api/Catalogo/Categorias");
            if (!respuesta.IsSuccessStatusCode) return Enumerable.Empty<CategoriaViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<CategoriaViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<CategoriaViewModel>();
        }

        public async Task<IEnumerable<EstadoViewModel>> ObtenerEstadosAsync()
        {
            var respuesta = await _httpClient.GetAsync("api/Catalogo/Estados");
            if (!respuesta.IsSuccessStatusCode) return Enumerable.Empty<EstadoViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<EstadoViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<EstadoViewModel>();
        }
    }
}
