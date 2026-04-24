using API_Proyecto_PrograAvanzadaWeb.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagenController : Controller
    {
        private readonly ImagenRepository _imagenRepository;
        private readonly IConfiguration _configuration;

        public ImagenController(ImagenRepository imagenRepository, IConfiguration configuration)
        {
            _imagenRepository = imagenRepository;
            _configuration = configuration;
        }

        private string ObtenerCarpeta()
        {
            var ruta = _configuration["RutaImagenes"]
                ?? Path.Combine(Directory.GetCurrentDirectory(), "Imagenes", "Materiales");

            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);

            return ruta;
        }


        [HttpPost("Subir/{materialId}")]
        public async Task<IActionResult> SubirImagenes(int materialId, List<IFormFile> archivos)
        {
            if (archivos == null || archivos.Count == 0)
                return BadRequest(new { mensaje = "No se enviaron archivos." });

            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            const long tamanoMaximo = 5 * 1024 * 1024; // 5 MB

            var carpeta = ObtenerCarpeta();
            var imagenesGuardadas = new List<object>();

            foreach (var archivo in archivos)
            {
                if (archivo.Length == 0) continue;

                if (archivo.Length > tamanoMaximo)
                    return BadRequest(new { mensaje = $"'{archivo.FileName}' supera el límite de 5MB." });

                var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
                if (!extensionesPermitidas.Contains(extension))
                    return BadRequest(new { mensaje = $"El formato '{extension}' no está permitido." });

                var nombreArchivo = $"{materialId}_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..8]}{extension}";
                var rutaFisica = Path.Combine(carpeta, nombreArchivo);

                using (var stream = new FileStream(rutaFisica, FileMode.Create))
                    await archivo.CopyToAsync(stream);

                var imagenId = await _imagenRepository.RegistrarImagenAsync(
                    nombreArchivo,
                    archivo.FileName,
                    materialId
                );

                imagenesGuardadas.Add(new { imagenId, nombreArchivo, nombreOriginal = archivo.FileName });
            }

            return Ok(new
            {
                mensaje = $"{imagenesGuardadas.Count} imagen(es) subida(s) exitosamente.",
                imagenes = imagenesGuardadas
            });
        }

        [HttpGet("Ver/{nombreArchivo}")]
        public IActionResult VerImagen(string nombreArchivo)
        {
            var nombreSeguro = Path.GetFileName(nombreArchivo);
            if (string.IsNullOrEmpty(nombreSeguro))
                return BadRequest(new { mensaje = "Nombre de archivo inválido." });

            var carpeta = ObtenerCarpeta();
            var rutaFisica = Path.Combine(carpeta, nombreSeguro);

            if (!System.IO.File.Exists(rutaFisica))
                return NotFound(new { mensaje = "Imagen no encontrada." });

            var extension = Path.GetExtension(nombreSeguro).ToLowerInvariant();
            var mimeType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".gif" => "image/gif",
                _ => "application/octet-stream"
            };

            var bytes = System.IO.File.ReadAllBytes(rutaFisica);
            return File(bytes, mimeType);
        }

        [HttpGet("Material/{materialId}")]
        public async Task<IActionResult> ObtenerImagenes(int materialId)
        {
            try
            {
                var imagenes = await _imagenRepository.ObtenerImagenesPorMaterialAsync(materialId);
                return Ok(imagenes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener imágenes.", detalle = ex.Message });
            }
        }

        [HttpDelete("{imagenId}")]
        public async Task<IActionResult> EliminarImagen(int imagenId)
        {
            try
            {
                var imagen = await _imagenRepository.ObtenerImagenPorIdAsync(imagenId);
                if (imagen == null)
                    return NotFound(new { mensaje = "La imagen no existe." });

                // Eliminación lógica → retorna el nombre del archivo
                var nombreArchivo = await _imagenRepository.EliminarImagenAsync(imagenId);

                // Eliminación física del archivo en disco
                if (!string.IsNullOrEmpty(nombreArchivo))
                {
                    var rutaFisica = Path.Combine(ObtenerCarpeta(), Path.GetFileName(nombreArchivo));
                    if (System.IO.File.Exists(rutaFisica))
                        System.IO.File.Delete(rutaFisica);
                }

                return Ok(new { mensaje = "Imagen eliminada exitosamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar la imagen.", detalle = ex.Message });
            }
        }

    }
}
