using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Repositories;
using API_Proyecto_PrograAvanzadaWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Proyecto_PrograAvanzadaWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatalogoController : Controller
    {

        private readonly ICatalogoRepository _catalogoRepository;
        private readonly IReservaRepository _reservaRepository;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        public CatalogoController(ICatalogoRepository catalogoRepository,
                                   IReservaRepository reservaRepository,
                                   EmailService emailService,
                                   IConfiguration configuration)
        {
            _catalogoRepository = catalogoRepository;
            _reservaRepository = reservaRepository;
            _emailService = emailService;
            _configuration = configuration;
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerCatalogo([FromQuery] int? estadoId)
        {
            try
            {
                var materiales = await _catalogoRepository.ObtenerCatalogoAsync(estadoId);

                return Ok(materiales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el catálogo.", detalle = ex.Message });
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerMaterialPorId(int id)
        {
            try
            {
                var material = await _catalogoRepository.ObtenerMaterialPorIdAsync(id);

                // Si el repositorio retorna null, el material no existe
                if (material == null)
                    return NotFound(new { mensaje = $"No se encontró el material con ID {id}." });

                return Ok(material);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el material.", detalle = ex.Message });
            }
        }


        [HttpPost("Registrar")]
        public async Task<IActionResult> RegistrarMaterial([FromBody] RegistrarMaterialDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var nuevoId = await _catalogoRepository.RegistrarMaterialAsync(dto);

                return StatusCode(201, new { mensaje = "Material registrado exitosamente.", materialId = nuevoId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }


        [HttpPut("Editar")]
        public async Task<IActionResult> EditarMaterial([FromBody] EditarMaterialDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exito = await _catalogoRepository.EditarMaterialAsync(dto);

                if (!exito)
                    return NotFound(new { mensaje = "No se encontró el material a editar." });

                return Ok(new { mensaje = "Material actualizado exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }


        [HttpPatch("CambiarEstado")]
        public async Task<IActionResult> CambiarEstadoMaterial([FromBody] CambiarEstadoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var exito = await _catalogoRepository.CambiarEstadoMaterialAsync(dto);

                if (!exito)
                    return NotFound(new { mensaje = "No se encontró el material especificado." });

                if (dto.Estado_ID == 7)
                {
                    var reservasPendientes = await _reservaRepository
                        .ObtenerReservasPendientesPorMaterialAsync(dto.Material_Catalogo_ID);

                    foreach (var reserva in reservasPendientes)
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
                        <p>Podés solicitarlo ingresando al catálogo:</p>
                        <p>
                            <a href='{urlMvc}/Catalogo' style='color:#0d6efd; font-weight:bold;'>
                                Ir al Catálogo
                            </a>
                        </p>
                    </div>";

                        await _emailService.EnviarCorreoAsync(
                            reserva.EmailUsuario,
                            $"Material disponible: {reserva.Titulo}",
                            html
                        );

                        // Cambiar estado de la reserva a "Notificada" (ID = 11)
                        await _reservaRepository.CambiarEstadoReservaAsync(
                            new CambiarEstadoReservaDTO
                            {
                                Reserva_ID = reserva.Reserva_ID,
                                Estado_ID = 11
                            }
                        );
                    }
                }

                return Ok(new { mensaje = "Estado del material actualizado exitosamente." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // ENDPOINT: GET /api/Catalogo/Categorias
        [HttpGet("Categorias")]
        public async Task<IActionResult> ObtenerCategorias()
        {
            try
            {
                var categorias = await _catalogoRepository.ObtenerCategoriasAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener categorías.", detalle = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Catalogo/Autores
        [HttpGet("Autores")]
        public async Task<IActionResult> ObtenerAutores()
        {
            try
            {
                var autores = await _catalogoRepository.ObtenerAutoresAsync();
                return Ok(autores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener autores.", detalle = ex.Message });
            }
        }


        // ENDPOINT: GET /api/Catalogo/Estados
        [HttpGet("Estados")]
        public async Task<IActionResult> ObtenerEstadosMaterial()
        {
            try
            {
                var estados = await _catalogoRepository.ObtenerEstadosMaterialAsync();
                return Ok(estados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener estados.", detalle = ex.Message });
            }
        }


    }
}
