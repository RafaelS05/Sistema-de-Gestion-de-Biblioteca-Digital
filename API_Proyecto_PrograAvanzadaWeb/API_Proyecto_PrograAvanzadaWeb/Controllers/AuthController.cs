using API_Proyecto_PrograAvanzadaWeb.Models;
using API_Proyecto_PrograAvanzadaWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.Registrar(request);

            if (!result.Exito)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.Login(request);

            if (!result.Exito)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost("olvido-contrasenna")]
        public async Task<IActionResult> OlvidoContrasenna([FromBody] ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.OlvidoContrasenna(request);
            return Ok(result);
        }

        [HttpPost("restablecer-contrasenna")]
        public async Task<IActionResult> RestablecerContrasenna([FromBody] ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.RestablecerContrasenna(request);

            if (!result.Exito)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpPost("cambiar-contrasenna")]
        public async Task<IActionResult> CambiarContrasenna([FromBody] CambiarContrasennaRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CambiarContrasenna(request);

            if (!result.Exito)
                return BadRequest(result);

            return Ok(result);
        }
    }
}