using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Filters;
using Proyecto_PrograAvanzadaWeb.Models;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    [SessionAuthorize]
    public class ReservaController : Controller
    {
        private readonly ReservaService _reservaService;

        public ReservaController(ReservaService reservaService)
        {
            _reservaService = reservaService;
        }


        // GET: /Reserva

        [HttpGet]
        public async Task<IActionResult> Index(int? estadoId, string? mensaje, string? error)
        {
            var rolSesion = HttpContext.Session.GetString("Rol");
            var usuarioIdStr = HttpContext.Session.GetString("UsuarioId");

            // Si no hay sesión activa, redirigir al login
            if (string.IsNullOrEmpty(rolSesion) || string.IsNullOrEmpty(usuarioIdStr))
                return RedirectToAction("Login", "Usuario");

            var estadosTask = _reservaService.ObtenerEstadosReservaAsync();

            IEnumerable<ReservaViewModel> reservas;

            if (rolSesion == "Administrador")
            {

                reservas = await _reservaService.ObtenerTodasReservasAsync(estadoId);
            }
            else
            {

                int usuarioId = int.Parse(usuarioIdStr);
                reservas = await _reservaService.ObtenerReservasPorUsuarioAsync(usuarioId, estadoId);
            }

            var viewModel = new ReservaIndexViewModel
            {
                Reservas = reservas,
                Estados = await estadosTask,
                FiltroEstadoId = estadoId,
                MensajeExito = mensaje,
                MensajeError = error
            };

            return View(viewModel);
        }


        // POST: /Reserva/Registrar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(int materialCatalogoId)
        {
            var usuarioIdStr = HttpContext.Session.GetString("UsuarioId");

            if (string.IsNullOrEmpty(usuarioIdStr))
                return RedirectToAction("Login", "Usuario");

            int usuarioId = int.Parse(usuarioIdStr);
            var (exito, mensajeRespuesta) = await _reservaService.RegistrarReservaAsync(materialCatalogoId, usuarioId);


            return exito
                ? RedirectToAction("Index", "Catalogo", new { mensaje = mensajeRespuesta })
                : RedirectToAction("Index", "Catalogo", new { error = mensajeRespuesta });
        }


        // POST: /Reserva/Cancelar

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int reservaId, int estadoCanceladoId)
        {
            var rolSesion = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(rolSesion))
                return RedirectToAction("Login", "Usuario");

            var (exito, mensajeRespuesta) = await _reservaService.CambiarEstadoReservaAsync(reservaId, estadoCanceladoId);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje = mensajeRespuesta })
                : RedirectToAction(nameof(Index), new { error = mensajeRespuesta });
        }


        // POST: /Reserva/CambiarEstado

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int reservaId, int estadoId)
        {
            var rolSesion = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(rolSesion))
                return RedirectToAction("Login", "Usuario");

            var (exito, mensajeRespuesta) = await _reservaService.CambiarEstadoReservaAsync(reservaId, estadoId);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje = mensajeRespuesta })
                : RedirectToAction(nameof(Index), new { error = mensajeRespuesta });
        }
    }
}