using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamosController : Controller
    {
        private readonly IMaterialPrestamoRepository _prestamoRepository;

        public PrestamosController(IMaterialPrestamoRepository prestamoRepository)
        {
            _prestamoRepository = prestamoRepository;
        }



        [HttpPost("Solicitar")]
        public async Task<IActionResult> SolicitarPrestamo([FromBody] SolicitarPrestamoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var prestamo = await _prestamoRepository.SolicitarPrestamoAsync(dto);

                return StatusCode(201, new
                {
                    mensaje = "Solicitud de préstamo registrada exitosamente.",
                    prestamo
                });
            }
            catch (Exception ex)
            {
                // Los RAISERROR del SP llegan aquí con el mensaje definido en el SP
                return BadRequest(new { mensaje = ex.Message });
            }
        }



        [HttpPatch("Aprobar")]
        public async Task<IActionResult> AprobarPrestamo([FromBody] AprobarPrestamoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exito = await _prestamoRepository.AprobarPrestamoAsync(dto);

                if (!exito)
                    return NotFound(new { mensaje = "No se encontró la solicitud de préstamo a aprobar." });

                return Ok(new { mensaje = "Préstamo aprobado exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }



        [HttpGet("Usuario/{usuarioId}")]
        public async Task<IActionResult> ObtenerPrestamosPorUsuario(int usuarioId)
        {
            try
            {
                var prestamos = await _prestamoRepository.ObtenerPrestamosPorUsuarioAsync(usuarioId);
                return Ok(prestamos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los préstamos.", detalle = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerTodosPrestamos([FromQuery] int? estadoId)
        {
            try
            {
                var prestamos = await _prestamoRepository.ObtenerTodosPrestamoAsync(estadoId);
                return Ok(prestamos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los préstamos.", detalle = ex.Message });
            }
        }

        // PATCH api/Prestamos/RegistrarDevolucion
        [HttpPatch("RegistrarDevolucion")]
        public async Task<IActionResult> RegistrarDevolucion([FromBody] RegistrarDevolucionDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exito = await _prestamoRepository.RegistrarDevolucionAsync(dto);

                if (!exito)
                    return NotFound(new { mensaje = "No se encontró el préstamo." });

                return Ok(new { mensaje = "Devolución registrada exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}