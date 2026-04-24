using Proyecto_PrograAvanzadaWeb.Models;
using System.Text.Json;

namespace Proyecto_PrograAvanzadaWeb.Services
{
    public class ImagenService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ImagenService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool Exito, string Mensaje)> SubirImagenesAsync(
            int materialId, IEnumerable<IFormFile> archivos)
        {
            using var contenido = new MultipartFormDataContent();

            foreach (var archivo in archivos)
            {
                if (archivo.Length == 0) continue;

                var streamContent = new StreamContent(archivo.OpenReadStream());
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(archivo.ContentType);

                contenido.Add(streamContent, "archivos", archivo.FileName);
            }

            var respuesta = await _httpClient.PostAsync($"api/Imagen/Subir/{materialId}", contenido);
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Imagen(es) subida(s) exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al subir las imágenes.");
            }
            catch
            {
                return (false, "Error al subir las imágenes.");
            }
        }


        // Obtiene todas las imágenes activas
        public async Task<IEnumerable<MaterialImagenViewModel>> ObtenerImagenesAsync(int materialId)
        {
            var respuesta = await _httpClient.GetAsync($"api/Imagen/Material/{materialId}");

            if (!respuesta.IsSuccessStatusCode)
                return Enumerable.Empty<MaterialImagenViewModel>();

            var json = await respuesta.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<MaterialImagenViewModel>>(json, _jsonOptions)
                   ?? Enumerable.Empty<MaterialImagenViewModel>();
        }


        // Elimina imagen por ID
        public async Task<(bool Exito, string Mensaje)> EliminarImagenAsync(int imagenId)
        {
            var respuesta = await _httpClient.DeleteAsync($"api/Imagen/{imagenId}");
            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            if (respuesta.IsSuccessStatusCode)
                return (true, "Imagen eliminada exitosamente.");

            try
            {
                var error = JsonSerializer.Deserialize<Dictionary<string, string>>(cuerpo, _jsonOptions);
                return (false, error?["mensaje"] ?? "Error al eliminar la imagen.");
            }
            catch
            {
                return (false, "Error al eliminar la imagen.");
            }
        }
    }
}
