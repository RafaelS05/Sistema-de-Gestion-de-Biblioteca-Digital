using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Models;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AuthService _authService;

        public UsuarioController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(Usuario usuario)
        {
            if (!ModelState.IsValid)
                return View(usuario);

            var result = await _authService.Registrar(usuario);

            if (!result)
            {
                ViewBag.Error = "No se pudo registrar";
                return View(usuario);
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            var result = await _authService.Login(usuario);

            if (result == null || !result.Exito)
            {
                ViewBag.Error = "Credenciales incorrectas";
                return View(usuario);
            }

            HttpContext.Session.SetString("UsuarioId", result.Usuario_ID.ToString());
            HttpContext.Session.SetString("NombreCompleto", result.NombreCompleto);
            HttpContext.Session.SetString("CorreoElectronico", result.CorreoElectronico);
            HttpContext.Session.SetString("Rol", result.Rol);

            return RedirectToAction("HomePage", "Home");
        }

        [HttpGet]
        public IActionResult OlvidoContrasenna()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OlvidoContrasenna(Usuario usuario)
        {
            var result = await _authService.OlvidoContrasenna(usuario.CorreoElectronico);

            if (!result.Exito)
            {
                ViewBag.Error = result.Mensaje;
                return View(usuario);
            }

            ViewBag.Mensaje = result.Mensaje;
            return View();
        }

        [HttpGet]
        public IActionResult RestablecerContrasenna(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                ViewBag.Error = "El enlace no es válido.";
                return View(new ResetPasswordViewModel());
            }

            return View(new ResetPasswordViewModel
            {
                Token = token
            });
        }

        [HttpPost]
        public async Task<IActionResult> RestablecerContrasenna(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.RestablecerContrasenna(model.Token, model.NuevaContrasenna);

            if (!result.Exito)
            {
                ViewBag.Error = result.Mensaje;
                return View(model);
            }

            TempData["Mensaje"] = result.Mensaje;
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult CambiarContrasenna()
        {
            if (HttpContext.Session.GetString("UsuarioId") == null)
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CambiarContrasenna(CambiarContrasennaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.NuevaContrasenna != model.ConfirmarContrasenna)
            {
                ModelState.AddModelError("", "La nueva contraseña y su confirmación no coinciden.");
                return View(model);
            }

            var usuarioIdString = HttpContext.Session.GetString("UsuarioId");

            if (string.IsNullOrWhiteSpace(usuarioIdString) || !int.TryParse(usuarioIdString, out int usuarioId))
            {
                TempData["Error"] = "La sesión no es válida. Inicie sesión nuevamente.";
                return RedirectToAction("Login");
            }

            var result = await _authService.CambiarContrasenna(
                usuarioId,
                model.ContrasennaActual,
                model.NuevaContrasenna
            );

            if (!result.Exito)
            {
                ViewBag.Error = result.Mensaje;
                return View(model);
            }

            ViewBag.Mensaje = result.Mensaje;
            ModelState.Clear();
            return View(new CambiarContrasennaViewModel());
        }
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UsuarioId");
            HttpContext.Session.Remove("NombreCompleto");
            HttpContext.Session.Remove("CorreoElectronico");
            HttpContext.Session.Remove("Rol");

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return RedirectToAction("Login", "Usuario");
        }
    }
}