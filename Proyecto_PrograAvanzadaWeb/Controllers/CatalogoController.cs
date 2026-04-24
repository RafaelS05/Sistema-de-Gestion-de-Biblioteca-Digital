using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Filters;
using Proyecto_PrograAvanzadaWeb.Models;
using Proyecto_PrograAvanzadaWeb.Services;

namespace Proyecto_PrograAvanzadaWeb.Controllers

{
    [SessionAuthorize]
    public class CatalogoController : Controller
    {
        private readonly CatalogoService _catalogoService;

        public CatalogoController(CatalogoService catalogoService)
        {
            _catalogoService = catalogoService;
        }

        // GET: /Catalogo
        [HttpGet]
        public async Task<IActionResult> Index(int? estadoId, int? categoriaId,
                                               string? mensaje, string? error)
        {
            // Las 3 listas para dropdowns se cargan en paralelo
            var categoriasTask = _catalogoService.ObtenerCategoriasAsync();
            var estadosTask = _catalogoService.ObtenerEstadosAsync();

            await Task.WhenAll(categoriasTask, estadosTask);

            var categorias = await categoriasTask;
            var estados = await estadosTask;



            var materiales = await _catalogoService.ObtenerCatalogoAsync(estadoId);

            if (categoriaId.HasValue)
                materiales = materiales.Where(m => m.Categoria_ID == categoriaId);

            var viewModel = new CatalogoIndexViewModel
            {
                Materiales = materiales,
                Categorias = categorias,
                Estados = estados,
                FiltroEstadoId = estadoId,
                FiltroCategoriaId = categoriaId,
                MensajeExito = mensaje,
                MensajeError = error
            };

            return View(viewModel);
        }


        // GET: /Catalogo/ObtenerDetalle/{id}
        [HttpGet]
        public async Task<IActionResult> ObtenerDetalle(int id)
        {
            var material = await _catalogoService.ObtenerMaterialPorIdAsync(id);

            if (material == null)
                return NotFound(new { mensaje = "Material no encontrado." });

            return Json(material);
        }


        // POST: /Catalogo/RegistrarMaterial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarMaterial(
            [Bind(Prefix = "FormRegistrar")] RegistrarMaterialViewModel vm)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index),
                    new { error = "Por favor completá todos los campos correctamente." });

            var (exito, mensaje) = await _catalogoService.RegistrarMaterialAsync(vm);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }

        // POST: /Catalogo/EditarMaterial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarMaterial(EditarMaterialViewModel vm)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(Index),
                    new { error = "Por favor completá todos los campos correctamente." });

            var (exito, mensaje) = await _catalogoService.EditarMaterialAsync(vm);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }


        // POST: /Catalogo/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int materialId, int estadoId)
        {
            var (exito, mensaje) = await _catalogoService.CambiarEstadoAsync(materialId, estadoId);

            return exito
                ? RedirectToAction(nameof(Index), new { mensaje })
                : RedirectToAction(nameof(Index), new { error = mensaje });
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCatalogo(int? estadoId)
        {
            var materiales = await _catalogoService.ObtenerCatalogoAsync(estadoId);
            return Json(materiales);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerMaterialesDisponibles()
        {
            var materiales = await _catalogoService.ObtenerCatalogoAsync(null);
            var disponibles = materiales.Where(m => m.NombreEstado == "Disponible");
            return Json(disponibles);
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerDetallePorCodigo(string codigo)
        {
            var materiales = await _catalogoService.ObtenerCatalogoAsync(null);
            var material = materiales.FirstOrDefault(m => m.Codigo == codigo);

            if (material == null)
                return NotFound();

            return Json(material);
        }
    }
}
