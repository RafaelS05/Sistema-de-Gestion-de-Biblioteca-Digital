using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Filters;
using Proyecto_PrograAvanzadaWeb.Models;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    [SessionAuthorize]
    public class ResenaController : Controller
    {
        private readonly ResenaService _resenaService;

        public ResenaController(ResenaService resenaService)
        {
            _resenaService = resenaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPorMaterial(int materialId)
        {
            var resenas = await _resenaService.ObtenerResenasPorMaterialAsync(materialId);
            return Json(resenas);
        }

        // RF-14: envía el formulario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(RegistrarResenaViewModel vm)
        {
            // Obtiene el ID del usuario desde la sesión
            var usuarioIdStr = HttpContext.Session.GetString("UsuarioId");
            Console.WriteLine($"UsuarioId en sesión: '{usuarioIdStr}'");
            Console.WriteLine($"MaterialId: {vm.Material_Catalogo_ID}");
            Console.WriteLine($"Calificacion: {vm.Calificacion}");
            Console.WriteLine($"Comentario: {vm.Comentario}");


            if (!int.TryParse(usuarioIdStr, out int usuarioId))
                return RedirectToAction("Index", "Catalogo",
                    new { error = "Debés iniciar sesión para dejar una reseña." });

            if (!ModelState.IsValid)
                return RedirectToAction("Index", "Catalogo",
                    new { error = "Completá todos los campos de la reseña." });

            var (exito, mensaje) = await _resenaService.RegistrarResenaAsync(vm, usuarioId);

            return exito
                ? RedirectToAction("Index", "Catalogo", new { mensaje })
                : RedirectToAction("Index", "Catalogo", new { error = mensaje });
        }

        // RF-15: Panel para ver y moderar reseñas pendientes
        [HttpGet]
        public async Task<IActionResult> Moderacion()
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Administrador")
                return RedirectToAction("Index", "Catalogo");

            var pendientes = await _resenaService.ObtenerResenasPendientesAsync();
            return View(pendientes);
        }

        // RF-15: admin aprueba o rechaza
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Moderar(int resenaId, int estadoId)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Administrador")
                return RedirectToAction("Index", "Catalogo");

            var (exito, mensaje) = await _resenaService.ModerarResenaAsync(resenaId, estadoId);

            return exito
                ? RedirectToAction(nameof(Moderacion), new { mensaje })
                : RedirectToAction(nameof(Moderacion), new { error = mensaje });
        }
    }
}
