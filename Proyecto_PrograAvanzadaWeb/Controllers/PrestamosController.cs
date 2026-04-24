using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Filters;
using Proyecto_PrograAvanzadaWeb.Models;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    [SessionAuthorize]
    public class PrestamosController : Controller
    {
        private readonly PrestamoService _prestamoService;

        public PrestamosController(PrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }


        // GET: /Prestamos
        // Admin ve todos los préstamos; el socio solo los suyos
        [HttpGet]
        public async Task<IActionResult> Index(string? mensaje, string? error)
        {
            var usuarioIdStr = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdStr))
                return RedirectToAction("Login", "Usuario");

            var usuarioId = int.Parse(usuarioIdStr);
            var rol = HttpContext.Session.GetString("Rol");

            var prestamos = rol == "Administrador"
                ? await _prestamoService.ObtenerTodosPrestamoAsync()
                : await _prestamoService.ObtenerPrestamosPorUsuarioAsync(usuarioId);

            var viewModel = new PrestamosIndexViewModel
            {
                Prestamos = prestamos,
                MensajeExito = mensaje,
                MensajeError = error
            };

            return View(viewModel);
        }


        // POST: /Prestamos/Solicitar  (RF-09)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Solicitar(SolicitarPrestamoViewModel vm)
        {
            var usuarioIdStr = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioIdStr))
                return RedirectToAction("Login", "Usuario");

            var usuarioId = int.Parse(usuarioIdStr);

            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index),
                    new { error = "Seleccioná un material para solicitar el préstamo." });

            var (exito, mensaje) = await _prestamoService.SolicitarPrestamoAsync(usuarioId, vm);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }


        // POST: /Prestamos/AprobarPrestamo  (RF-10)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprobarPrestamo(int prestamoId)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Administrador")
                return RedirectToAction("Login", "Usuario");

            var (exito, mensaje) = await _prestamoService.AprobarPrestamoAsync(prestamoId);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }

        // POST: /Prestamos/RegistrarDevolucion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarDevolucion(int prestamoId, string estadoResultante)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "Administrador")
                return RedirectToAction("Login", "Usuario");

            if (string.IsNullOrEmpty(estadoResultante))
                return RedirectToAction(nameof(Index),
                    new { error = "Debés seleccionar el estado resultante del material." });

            var (exito, mensaje) = await _prestamoService.RegistrarDevolucionAsync(prestamoId, estadoResultante);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }
    }
}
