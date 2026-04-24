using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Repositories;
using API_Proyecto_PrograAvanzadaWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservaController : ControllerBase
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        public ReservaController(IReservaRepository reservaRepository,
                                  EmailService emailService,
                                  IConfiguration configuration)
        {
            _reservaRepository = reservaRepository;
            _emailService = emailService;
            _configuration = configuration;
        }


        // ENDPOINT: POST /api/Reserva/Registrar

        [HttpPost("Registrar")]
        public async Task<IActionResult> RegistrarReserva([FromBody] RegistrarReservaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var nuevaId = await _reservaRepository.RegistrarReservaAsync(dto);
                return StatusCode(201, new { mensaje = "Reserva registrada exitosamente.", reservaId = nuevaId });
            }
            catch (Exception ex)
            {

                return BadRequest(new { mensaje = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Reserva/MisReservas/{usuarioId}

        // ----------------------------------------------------------
        [HttpGet("MisReservas/{usuarioId}")]
        public async Task<IActionResult> ObtenerReservasPorUsuario(int usuarioId, [FromQuery] int? estadoId)
        {
            try
            {
                var reservas = await _reservaRepository.ObtenerReservasPorUsuarioAsync(usuarioId, estadoId);
                return Ok(reservas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener las reservas.", detalle = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Reserva

        [HttpGet]
        public async Task<IActionResult> ObtenerTodasReservas([FromQuery] int? estadoId)
        {
            try
            {
                var reservas = await _reservaRepository.ObtenerTodasReservasAsync(estadoId);
                return Ok(reservas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener las reservas.", detalle = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Reserva/{id}

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerReservaPorId(int id)
        {
            try
            {
                var reserva = await _reservaRepository.ObtenerReservaPorIdAsync(id);

                if (reserva == null)
                    return NotFound(new { mensaje = $"No se encontró la reserva con ID {id}." });

                return Ok(reserva);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener la reserva.", detalle = ex.Message });
            }
        }


        // ENDPOINT: PATCH /api/Reserva/CambiarEstado

        [HttpPatch("CambiarEstado")]
        public async Task<IActionResult> CambiarEstadoReserva([FromBody] CambiarEstadoReservaDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {

                var reserva = await _reservaRepository.ObtenerReservaPorIdAsync(dto.Reserva_ID);

                if (reserva == null)
                    return NotFound(new { mensaje = "No se encontró la reserva especificada." });

                var exito = await _reservaRepository.CambiarEstadoReservaAsync(dto);

                if (!exito)
                    return NotFound(new { mensaje = "No se encontró la reserva especificada." });

                var idNotificada = await ObtenerEstadoIdPorNombreAsync("Notificada");


                if (dto.Estado_ID == idNotificada)
                {
                    string urlMvc = _configuration["FrontendUrls:MvcUrl"] ?? "https://localhost:7050";

                    string html = $@"
                <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
                    <h2>¡Material disponible!</h2>
                    <p>Hola {reserva.NombreUsuario},</p>
                    <p>El material que reservaste ya está disponible en la Biblioteca Digital:</p>
                    <div style='background:#f5f5f5; padding:12px; border-radius:8px; margin:12px 0;'>
                        <strong>{reserva.Titulo}</strong><br/>
                        <span style='color:#666'>Código: {reserva.Codigo}</span><br/>
                        <span style='color:#666'>Autor: {reserva.NombreAutor}</span>
                    </div>

                    <p style='color:#999; font-size:12px;'>
                        Este correo fue generado automáticamente.
                    </p>
                </div>";

                    await _emailService.EnviarCorreoAsync(
                        reserva.EmailUsuario,
                        $"Material disponible: {reserva.Titulo}",
                        html
                    );
                }

                return Ok(new { mensaje = "Estado de la reserva actualizado exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // ENDPOINT: POST /api/Reserva/NotificarDisponibilidad/{materialId}

        [HttpPost("NotificarDisponibilidad/{materialId}")]
        public async Task<IActionResult> NotificarDisponibilidad(int materialId)
        {
            try
            {
                var reservasPendientes = await _reservaRepository
                    .ObtenerReservasPendientesPorMaterialAsync(materialId);

                if (!reservasPendientes.Any())
                    return NotFound(new { mensaje = "No hay reservas pendientes para este material." });

                string urlMvc = _configuration["FrontendUrls:MvcUrl"] ?? "https://localhost:7069";
                int notificadas = 0;

                foreach (var reserva in reservasPendientes)
                {

                    string html = $@"
                        <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
                            <h2>¡Material disponible!</h2>
                            <p>Hola {reserva.NombreUsuario},</p>
                            <p>El material que reservaste ya está disponible en la Biblioteca Digital:</p>
                            <div style='background:#f5f5f5; padding:12px; border-radius:8px; margin:12px 0;'>
                                <strong>{reserva.Titulo}</strong><br/>
                                <span style='color:#666'>Código: {reserva.Codigo}</span><br/>
                                <span style='color:#666'>Autor: {reserva.NombreAutor}</span>
                            </div>
                            <p>Podés solicitarlo ahora ingresando al catálogo</p>
                            
                            <p style='color:#999; font-size:12px;'>
                                Este correo fue generado automáticamente. Por favor no respondas a este mensaje.
                            </p>
                        </div>";

                    await _emailService.EnviarCorreoAsync(
                        reserva.EmailUsuario,
                        $"Material disponible: {reserva.Titulo}",
                        html
                    );

                    // Cambiar estado de la reserva a "Notificada"
                    await _reservaRepository.CambiarEstadoReservaAsync(new CambiarEstadoReservaDTO
                    {
                        Reserva_ID = reserva.Reserva_ID,
                        Estado_ID = await ObtenerEstadoIdPorNombreAsync("Notificada")
                    });

                    notificadas++;
                }

                return Ok(new
                {
                    mensaje = $"Se notificó a {notificadas} socio(s) con reservas pendientes.",
                    notificadas
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al enviar notificaciones.", detalle = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Reserva/Estados

        [HttpGet("Estados")]
        public async Task<IActionResult> ObtenerEstadosReserva()
        {
            try
            {
                var estados = await _reservaRepository.ObtenerEstadosReservaAsync();
                return Ok(estados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los estados.", detalle = ex.Message });
            }
        }



        private async Task<int> ObtenerEstadoIdPorNombreAsync(string nombreEstado)
        {
            var estados = await _reservaRepository.ObtenerEstadosReservaAsync();
            return estados.FirstOrDefault(e => e.Estado == nombreEstado)?.Estado_ID ?? 0;
        }
    }
}