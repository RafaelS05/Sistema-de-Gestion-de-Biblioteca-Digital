using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResenaController : Controller
    {

        private readonly ResenaRepository _resenaRepository;

        public ResenaController(ResenaRepository resenaRepository)
        {
            _resenaRepository = resenaRepository;
        }

        // RF-14: registra una reseña
        [HttpPost("Registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarResenaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var id = await _resenaRepository.RegistrarResenaAsync(dto);
                return StatusCode(201, new { mensaje = "Reseña registrada. Quedará visible tras aprobación.", resenaId = id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // reseñas aprobadas
        [HttpGet("Material/{materialId}")]
        public async Task<IActionResult> ObtenerPorMaterial(int materialId)
        {
            var resenas = await _resenaRepository.ObtenerResenasPorMaterialAsync(materialId, soloAprobadas: true);
            return Ok(resenas);
        }

        // reseñas incluyendo pendientes
        [HttpGet("Material/{materialId}/Todas")]
        public async Task<IActionResult> ObtenerTodasPorMaterial(int materialId)
        {
            var resenas = await _resenaRepository.ObtenerResenasPorMaterialAsync(materialId, soloAprobadas: false);
            return Ok(resenas);
        }

        // RF-15: reseñas pendientes
        [HttpGet("Pendientes")]
        public async Task<IActionResult> ObtenerPendientes()
        {
            var resenas = await _resenaRepository.ObtenerResenasPendientesAsync();
            return Ok(resenas);
        }

        // RF-15: Aprobar o rechazar
        [HttpPatch("Moderar")]
        public async Task<IActionResult> Moderar([FromBody] ModerarResenaDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _resenaRepository.ModerarResenaAsync(dto);
                var accion = dto.Estado_ID == 1 ? "aprobada" : "rechazada";
                return Ok(new { mensaje = $"Reseña {accion} exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
