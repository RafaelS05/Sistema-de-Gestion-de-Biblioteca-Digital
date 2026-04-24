// ── Modal Solicitar: cargar materiales disponibles ───────────
var modalSolicitar = document.getElementById('modalSolicitar');
if (modalSolicitar) {
    modalSolicitar.addEventListener('show.bs.modal', async function () {
        var select = document.getElementById('materialSelect');
        var btnConf = document.getElementById('btnConfirmar');

        select.innerHTML = '<option value="">Cargando...</option>';
        select.disabled = true;
        btnConf.disabled = true;
        document.getElementById('materialInfo').classList.add('d-none');

        try {
            var res = await fetch('/Catalogo/ObtenerMaterialesDisponibles');
            var materiales = await res.json();

            select.innerHTML = '<option value="">— Seleccioná un material —</option>';
            select.disabled = false;

            if (materiales.length === 0) {
                select.innerHTML = '<option value="">No hay materiales disponibles</option>';
                return;
            }

            materiales.forEach(function (m) {
                var opt = document.createElement('option');

                opt.value = m.material_Catalogo_ID
                    ?? m.materialCatalogoId
                    ?? m.Material_Catalogo_ID;

                opt.textContent = (m.titulo ?? m.Titulo)
                    + ' (' + (m.codigo ?? m.Codigo) + ')'
                    + ' — ' + (m.cantidadDisponible ?? m.CantidadDisponible) + ' disp.';

                opt.dataset.disponible = m.cantidadDisponible ?? m.CantidadDisponible;
                opt.dataset.total = m.cantidadTotal ?? m.CantidadTotal;
                select.appendChild(opt);
            });

        } catch (e) {
            select.innerHTML = '<option value="">Error al cargar materiales</option>';
        }
    });

    // ── Mostrar info del material seleccionado ───────────────
    document.getElementById('materialSelect').addEventListener('change', function () {
        var opt = this.options[this.selectedIndex];
        var panel = document.getElementById('materialInfo');
        var btnConf = document.getElementById('btnConfirmar');

        if (this.value && opt.dataset.disponible !== undefined) {
            document.getElementById('infoDisponible').textContent = opt.dataset.disponible;
            document.getElementById('infoTotal').textContent = opt.dataset.total;
            panel.classList.remove('d-none');
            btnConf.disabled = parseInt(opt.dataset.disponible) <= 0;
        } else {
            panel.classList.add('d-none');
            btnConf.disabled = true;
        }
    });
}


// ── Modal Aprobar ────────────────────────────────────────────
var modalAprobar = document.getElementById('modalAprobar');
if (modalAprobar) {
    modalAprobar.addEventListener('show.bs.modal', function (e) {
        var btn = e.relatedTarget;
        document.getElementById('modalPrestamoId').value = btn.dataset.id;
        document.getElementById('modalTituloMaterial').textContent = btn.dataset.titulo;
        document.getElementById('modalNombreUsuario').textContent = btn.dataset.usuario;
    });
}


// ── Modal Devolución ─────────────────────────────────────────
var modalDevolucion = document.getElementById('modalDevolucion');
if (modalDevolucion) {
    modalDevolucion.addEventListener('show.bs.modal', function (e) {
        var btn = e.relatedTarget;
        document.getElementById('devPrestamoId').value = btn.dataset.id;
        document.getElementById('devTituloMaterial').textContent = btn.dataset.titulo;
        document.getElementById('devNombreUsuario').textContent = btn.dataset.usuario;
    });
}