using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    public class ImagenController : Controller
    {
        private readonly ImagenService _imagenService;

        public ImagenController(ImagenService imagenService)
        {
            _imagenService = imagenService;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubirImagenes(int materialId, List<IFormFile> archivos)
        {
            // Validación básica en la Web antes de llamar a la API
            if (archivos == null || archivos.Count == 0)
                return RedirectToAction("Index", "Catalogo",
                    new { error = "Seleccioná al menos una imagen." });

            var (exito, mensaje) = await _imagenService.SubirImagenesAsync(materialId, archivos);

            return exito
                ? RedirectToAction("Index", "Catalogo", new { mensaje })
                : RedirectToAction("Index", "Catalogo", new { error = mensaje });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarImagen(int imagenId, int materialId)
        {
            var (exito, mensaje) = await _imagenService.EliminarImagenAsync(imagenId);

            return exito
                ? RedirectToAction("Index", "Catalogo", new { mensaje })
                : RedirectToAction("Index", "Catalogo", new { error = mensaje });
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerImagenes(int materialId)
        {
            var imagenes = await _imagenService.ObtenerImagenesAsync(materialId);
            return Json(imagenes);
        }
    }
}
