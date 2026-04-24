// URL base de la API para servir imágenes
const API_BASE_URL = 'https://localhost:7115';

// ── Búsqueda en tiempo real ──────────────────────────────────
document.getElementById('searchInput')?.addEventListener('input', function () {
    const q = this.value.toLowerCase().trim();
    document.querySelectorAll('.card-wrap').forEach(w => {
        w.style.display = (w.dataset.titulo || '').includes(q) ? '' : 'none';
    });
});


// ── Carga de imágenes de portada al iniciar ──────────────────
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('[id^="img-wrap-"]').forEach(el => {
        const id = el.id.replace('img-wrap-', '');
        if (id && !isNaN(id)) cargarImagenPortada(Number(id));
    });
});


// ── Carga imagen de portada de una tarjeta ───────────────────
async function cargarImagenPortada(materialId) {
    const wrap = document.getElementById(`img-wrap-${materialId}`);
    const placeholder = document.getElementById(`placeholder-${materialId}`);
    if (!wrap) return;

    try {
        const res = await fetch(`/Imagen/ObtenerImagenes?materialId=${materialId}`);
        const imagenes = await res.json();

        if (imagenes && imagenes.length > 0) {
            // Tiene imágenes: muestra la primera como portada
            const img = document.createElement('img');
            img.src = `${API_BASE_URL}/api/Imagen/Ver/${imagenes[0].rutaImagen}`;
            img.alt = imagenes[0].nombreOriginal;
            img.style.cssText = 'width:100%;height:100%;object-fit:cover;';

            if (placeholder) placeholder.style.display = 'none';
            wrap.insertBefore(img, wrap.querySelector('.card-state-bar'));
        } else {
            // Sin imágenes: muestra ícono de libro
            if (placeholder)
                placeholder.innerHTML = `
                    <i class="bi bi-book fs-2 text-secondary"></i>
                    <small class="text-muted">Sin imagen</small>`;
        }
    } catch {
        if (placeholder)
            placeholder.innerHTML = `
                <i class="bi bi-book fs-2 text-secondary"></i>
                <small class="text-muted">Sin imagen</small>`;
    }
}


// ── Modal Detalle ────────────────────────────────────────────
async function abrirDetalle(id) {
    const rolSesion = window.APP_ROL ?? '';
    const modal = new bootstrap.Modal(document.getElementById('modalDetalle'));
    document.getElementById('detalleBody').innerHTML =
        '<div class="text-center py-5"><div class="spinner-border text-primary" role="status"></div></div>';
    modal.show();

    try {
        const data = await (await fetch(`/Catalogo/ObtenerDetalle/${id}`)).json();
        document.getElementById('detalleTitulo').textContent = data.titulo;

        let galeriaHtml = '';
        try {
            const imgs = await (await fetch(`/Imagen/ObtenerImagenes?materialId=${id}`)).json();
            if (imgs && imgs.length > 0) {
                const controles = imgs.length > 1 ? `
                    <button class="carousel-control-prev" type="button"
                            data-bs-target="#carrusel-${id}" data-bs-slide="prev">
                        <span class="carousel-control-prev-icon"></span>
                    </button>
                    <button class="carousel-control-next" type="button"
                            data-bs-target="#carrusel-${id}" data-bs-slide="next">
                        <span class="carousel-control-next-icon"></span>
                    </button>` : '';

                galeriaHtml = `
                    <div class="col-12">
                        <div id="carrusel-${id}" class="carousel slide mb-3" data-bs-ride="carousel">
                            <div class="carousel-inner rounded-3 overflow-hidden"
                                 style="height:440px;background:#f8f9fa">
                                ${imgs.map((img, i) => `
                                    <div class="carousel-item ${i === 0 ? 'active' : ''}">
                                        <img src="${API_BASE_URL}/api/Imagen/Ver/${img.rutaImagen}"
                                             class="w-100"
                                             style="height:440px;object-fit:contain;"
                                             alt="${img.nombreOriginal}" />
                                    </div>`).join('')}
                            </div>
                            ${controles}
                        </div>
                    </div>`;
            }
        } catch { }

        document.getElementById('detalleBody').innerHTML = `
            <div class="row g-3">
                ${galeriaHtml}
                <div class="col-sm-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <small class="text-muted d-block mb-1">Código</small>
                        <code class="text-primary">${data.codigo}</code>
                    </div>
                </div>

                <div class="col-sm-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <small class="text-muted d-block mb-1">Estado</small>
                            <span class="badge bg-secondary mt-2">${data.nombreEstado}</span>
                    </div>
                </div>

                <div class="col-sm-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <small class="text-muted d-block mb-1">Autor</small>
                        <span><i class="bi bi-person-fill me-1"></i>${data.nombreAutor}</span>
                    </div>
                </div>

                <div class="col-sm-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <small class="text-muted d-block mb-1">Categoría</small>
                        <span>${data.categoria ?? ''}</span>
                    </div>
                </div>

                <div class="col-12">
                    <div class="p-3 rounded-3 bg-light">
                        <small class="text-muted d-block mb-1">Descripción</small>
                        <p class="mb-0 text-secondary">${data.descripcion}</p>
                    </div>
                </div>

                 ${rolSesion == 'Administrador' ? `
                <div class="col-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <div class="fw-bold fs-3 text-primary">${data.cantidadDisponible}</div>
                        <small class="text-muted">Disponibles</small>
                    </div>
                </div>
                <div class="col-6 text-center">
                    <div class="p-1 rounded-3 bg-light">
                        <div class="fw-bold fs-3 text-secondary">${data.cantidadTotal}</div>
                        <small class="text-muted">Total</small>
                    </div>
                </div>` : ''}


                <div class="col-12">
                    <small class="text-muted">
                        <i class="bi bi-calendar3 me-1"></i>
                        Registrado el ${new Date(data.fechaCreacion).toLocaleDateString('es-CR')}
                    </small>
                </div>
                ${data.cantidadDisponible === 0 && rolSesion !== 'Administrador' ? `
                <div class="col-12 mt-2">
                    <form action="/Reserva/Registrar" method="post">
                        <input type="hidden" name="__RequestVerificationToken"
                               value="${document.querySelector('input[name=__RequestVerificationToken]')?.value ?? ''}" />
                        <input type="hidden" name="materialCatalogoId" value="${data.material_Catalogo_ID}" />
                        <button type="submit" class="btn btn-primary w-100">
                            <i class="bi bi-bookmark-heart me-1"></i> Reservar este material
                        </button>
                    </form>
                </div>` : ''}


                <div class="col-12 mt-2">
                    <hr />
                        <h6 class="fw-bold mb-3">
                            <i class="bi bi-star-fill text-warning me-1"></i>
                                Reseñas
                            <span class="badge bg-secondary ms-1" id="contadorResenas">...</span>
                        </h6>
 
                        <div id="listaResenas">
                            <div class="text-center py-2">
                                <div class="spinner-border spinner-border-sm text-primary" role="status"></div>
                            </div>
                        </div>
 
                ${rolSesion !== 'Administrador' ? `
                <hr />
                    <h6 class="fw-semibold mb-2">Dejá tu reseña</h6>
                         <div class="mb-2">
                            <label class="form-label small fw-semibold">Calificación</label>
                                <div class="d-flex gap-1" id="starSelector">
                                ${[1, 2, 3, 4, 5].map(n => `
                                    <i class="bi bi-star fs-5 text-warning star-btn"
                                       data-val="${n}"
                                       style="cursor:pointer"
                                        onclick="seleccionarEstrella(${n})"></i>
                                `).join('')}
                                </div>

                            <input type="hidden" id="resenaCalificacion" value="0" />
                        </div>

                         <div class="mb-2">
                            <label class="form-label small fw-semibold">Comentario</label>
                                <textarea id="resenaComentario" class="form-control form-control-sm"
                                          rows="3" maxlength="1000"
                                          placeholder="Compartí tu experiencia con este material..."></textarea>
                        </div>

                        <button type="button" class="btn btn-primary btn-sm w-100"
                                onclick="enviarResena(${data.material_Catalogo_ID})">
                                <i class="bi bi-send me-1"></i> Enviar reseña
                        </button>` : ''}
                </div>
            </div>`;
        await cargarResenas(id);
    } catch {
        document.getElementById('detalleBody').innerHTML =
            '<p class="text-danger text-center py-4">Error al cargar el detalle.</p>';
    }
}

// ── Modal Editar ─────────────────────────────────────────────
async function abrirEditar(id, event) {
    event.stopPropagation();

    try {
        const data = await (await fetch(`/Catalogo/ObtenerDetalle/${id}`)).json();

        // Precarga los campos del formulario
        document.getElementById('editId').value = data.material_Catalogo_ID;
        document.getElementById('editCodigo').value = data.codigo;
        document.getElementById('editTitulo').value = data.titulo;
        document.getElementById('editDescripcion').value = data.descripcion;
        document.getElementById('editNombreAutor').value = data.nombreAutor;
        document.getElementById('editCantidadTotal').value = data.cantidadTotal;
        document.getElementById('editCantidadDisponible').value = data.cantidadDisponible;
        document.getElementById('editCategoria').value = data.categoria_ID;
        document.getElementById('editEstado').value = data.estado_ID;

        document.getElementById('previewEditar').innerHTML = '';
        document.getElementById('archivosEditar').value = '';

        // Guarda ID para subir imágenes
        document.getElementById('subirMaterialId').value = id;

        // Carga las imágenes del material
        await cargarGaleriaEditar(id);

        new bootstrap.Modal(document.getElementById('modalEditar')).show();

    } catch (e) {
        console.error('abrirEditar error:', e);
        alert('Error al cargar los datos del material.');
    }
}


// ── Cargar imágenes en modal de edición ───────────────────────
async function cargarGaleriaEditar(materialId) {
    const galeria = document.getElementById('galeriaEditar');
    if (!galeria) return;

    galeria.innerHTML = `<small class="text-muted">
        <span class="spinner-border spinner-border-sm me-1" role="status"></span>
        Cargando imágenes...</small>`;

    try {
        const res = await fetch(`/Imagen/ObtenerImagenes?materialId=${materialId}`);
        const imagenes = await res.json();

        if (!imagenes || imagenes.length === 0) {
            galeria.innerHTML = '<small class="text-muted fst-italic">Sin imágenes todavía.</small>';
            return;
        }

        galeria.innerHTML = imagenes.map(img => `
            <div class="preview-item" id="preview-img-${img.imagen_ID}">
                <img src="${API_BASE_URL}/api/Imagen/Ver/${img.rutaImagen}"
                     alt="${img.nombreOriginal}" title="${img.nombreOriginal}" />
                <button type="button" class="btn-remove-img"
                        onclick="eliminarImagenExistente(${img.imagen_ID}, ${materialId}, this)"
                        title="Eliminar">
                    <i class="bi bi-x"></i>
                </button>
            </div>`).join('');
    } catch {
        galeria.innerHTML = '<small class="text-danger">Error al cargar imágenes.</small>';
    }
}


// ── Previsualizar imágenes antes de subir ────────────────────
function previsualizarImagenes(input, containerId) {
    const container = document.getElementById(containerId);
    if (!container || !input.files) return;

    Array.from(input.files).forEach(archivo => {
        if (!archivo.type.startsWith('image/')) return;
        const reader = new FileReader();
        reader.onload = function (e) {
            const item = document.createElement('div');
            item.className = 'preview-item';
            item.innerHTML = `
                <img src="${e.target.result}" alt="${archivo.name}" title="${archivo.name}" />
                <button type="button" class="btn-remove-img"
                        onclick="this.closest('.preview-item').remove()" title="Quitar">
                    <i class="bi bi-x"></i>
                </button>`;
            container.appendChild(item);
        };
        reader.readAsDataURL(archivo);
    });
}


// ── Eliminar imagen existente ────────────────────────────────
async function eliminarImagenExistente(imagenId, materialId, btn) {
    if (!confirm('¿Eliminar esta imagen? No se puede deshacer.')) return;

    btn.disabled = true;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm" style="width:10px;height:10px"></span>';

    try {
        const token = document.querySelector(
            '#formSubirImagenes input[name="__RequestVerificationToken"]')?.value;
        const fd = new FormData();
        fd.append('imagenId', imagenId);
        fd.append('materialId', materialId);
        if (token) fd.append('__RequestVerificationToken', token);

        const res = await fetch('/Imagen/EliminarImagen', { method: 'POST', body: fd });

        if (res.ok || res.redirected) {
            const item = document.getElementById(`preview-img-${imagenId}`);
            if (item) {
                item.style.transition = 'opacity .25s, transform .25s';
                item.style.opacity = '0';
                item.style.transform = 'scale(0.8)';
                setTimeout(() => item.remove(), 250);
            }
            cargarImagenPortada(materialId);
        } else {
            alert('Error al eliminar la imagen.');
            btn.disabled = false;
            btn.innerHTML = '<i class="bi bi-x"></i>';
        }
    } catch {
        alert('Error de conexión.');
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-x"></i>';
    }
}


// ── Guardar material nuevo con imágenes ────────────────────────
async function guardarMaterialConImagenes() {
    const form = document.getElementById('formRegistrar');
    const input = document.getElementById('archivosRegistrar');

    if (!form.checkValidity()) { form.reportValidity(); return; }

    const btn = event.currentTarget;
    btn.disabled = true;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span> Guardando...';

    try {
        const fd = new FormData(form);
        const res = await fetch(form.action, { method: 'POST', body: fd });
        if (!res.ok) {
            console.error('Error guardando material:', await res.text());
            alert('Error al guardar el material. Revisá la consola.');
            btn.disabled = false;
            btn.innerHTML = '<i class="bi bi-save me-1"></i> Guardar';
            return;
        }

        const codigoInput = form.querySelector('[name="FormRegistrar.Codigo"]');
        if (input && input.files.length > 0 && codigoInput?.value) {
            try {
                const matRes = await fetch(
                    `/Catalogo/ObtenerDetallePorCodigo?codigo=${encodeURIComponent(codigoInput.value)}`
                );
                if (matRes.ok) {
                    const mat = await matRes.json();
                    if (mat?.material_Catalogo_ID)
                        await subirArchivos(mat.material_Catalogo_ID, input.files);
                }
            } catch { }
        }

        mostrarToast('Material registrado exitosamente.');
        setTimeout(() => window.location.href = '/Catalogo/Index', 1500);

    } catch {
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-save me-1"></i> Guardar';
        form.submit();
    }
}


// ── Guardar edición + imágenes nuevas ────────────────────────
async function guardarEdicionConImagenes() {
    const form = document.getElementById('formEditar');
    const input = document.getElementById('archivosEditar');
    const materialId = document.getElementById('editId').value;

    if (!form.checkValidity()) { form.reportValidity(); return; }

    const btn = event.currentTarget;
    btn.disabled = true;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span> Guardando...';

    try {
        // Paso 1: Guarda los datos de edición
        const fd = new FormData(form);
        await fetch(form.action, { method: 'POST', body: fd });

        // Paso 2: Sube imágenes nuevas si las hay
        if (input && input.files.length > 0)
            await subirArchivos(materialId, input.files);

        mostrarToast('Material actualizado exitosamente.');
        setTimeout(() => window.location.href = '/Catalogo/Index', 1500);

    } catch {
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-save me-1"></i> Guardar Cambios';
        form.submit();
    }
}


// ── subir archivos a la API via Web Controller ───────
async function subirArchivos(materialId, archivos) {
    const token = document.querySelector(
        '#formSubirImagenes input[name="__RequestVerificationToken"]')?.value;

    const fd = new FormData();
    fd.append('materialId', materialId);
    Array.from(archivos).forEach(f => fd.append('archivos', f));
    if (token) fd.append('__RequestVerificationToken', token);

    await fetch('/Imagen/SubirImagenes', { method: 'POST', body: fd });
}

async function cargarResenas(materialId) {
    const lista = document.getElementById('listaResenas');
    const contador = document.getElementById('contadorResenas');
    if (!lista) return;

    try {
        const res = await fetch(`/Resena/ObtenerPorMaterial?materialId=${materialId}`);
        const resenas = await res.json();

        if (contador) contador.textContent = resenas.length;

        if (!resenas || resenas.length === 0) {
            lista.innerHTML = '<p class="text-muted small fst-italic">Aún no hay reseñas aprobadas para este material.</p>';
            return;
        }

        lista.innerHTML = resenas.map(r => `
            <div class="card card-body bg-light border-0 mb-2 p-3">
                <div class="d-flex justify-content-between align-items-start mb-1">
                    <div>
                        <span class="fw-semibold small">${r.nombreUsuario}</span>
                        <span class="ms-2">${generarEstrellas(r.calificacion)}</span>
                    </div>
                    <small class="text-muted">${new Date(r.fechaCreacion).toLocaleDateString('es-CR')}</small>
                </div>
                <p class="mb-0 small text-secondary">${r.comentario}</p>
            </div>`).join('');
    } catch {
        if (lista) lista.innerHTML = '<p class="text-danger small">Error al cargar reseñas.</p>';
    }
}


// ── Selección de estrellas en el formulario ──────────────────
function seleccionarEstrella(valor) {
    document.getElementById('resenaCalificacion').value = valor;
    const estrellas = document.querySelectorAll('.star-btn');
    estrellas.forEach((s, i) => {
        s.className = i < valor
            ? 'bi bi-star-fill fs-5 text-warning star-btn'
            : 'bi bi-star fs-5 text-warning star-btn';
        s.style.cursor = 'pointer';
    });
}


// ── Enviar reseña ────────────────────────────────────────────
async function enviarResena(materialId) {
    const calificacion = parseInt(document.getElementById('resenaCalificacion').value);
    const comentario = document.getElementById('resenaComentario').value.trim();
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

    if (!calificacion || calificacion < 1) {
        alert('Seleccioná una calificación antes de enviar.'); return;
    }
    if (!comentario) {
        alert('Escribí un comentario antes de enviar.'); return;
    }

    const fd = new FormData();
    fd.append('Calificacion', calificacion);
    fd.append('Comentario', comentario);
    fd.append('Material_Catalogo_ID', materialId);
    if (token) fd.append('__RequestVerificationToken', token);

    const btn = event.currentTarget;
    btn.disabled = true;
    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>Enviando...';

    try {
        const res = await fetch('/Resena/Registrar', { method: 'POST', body: fd });

        if (res.ok || res.redirected) {
            // Limpia el formulario y muestra mensaje de éxito
            document.getElementById('resenaComentario').value = '';
            seleccionarEstrella(0);
            btn.innerHTML = '<i class="bi bi-check-lg me-1"></i>¡Reseña enviada!';
            btn.className = 'btn btn-success btn-sm w-100';

            // Muestra mensaje informativo
            const lista = document.getElementById('listaResenas');
            if (lista) {
                const aviso = document.createElement('div');
                aviso.className = 'alert alert-info small py-2 mt-2';
                aviso.textContent = 'Tu reseña fue enviada y quedará visible tras ser aprobada.';
                lista.prepend(aviso);
            }
        } else {
            alert('No se pudo enviar la reseña. Intentá de nuevo.');
            btn.disabled = false;
            btn.innerHTML = '<i class="bi bi-send me-1"></i>Enviar reseña';
        }
    } catch {
        alert('Error de conexión.');
        btn.disabled = false;
        btn.innerHTML = '<i class="bi bi-send me-1"></i>Enviar reseña';
    }
}


// ── Helper: genera HTML de estrellas ────────────────────────
function generarEstrellas(calificacion) {
    let html = '';
    for (let i = 1; i <= 5; i++)
        html += i <= calificacion
            ? '<i class="bi bi-star-fill text-warning" style="font-size:.8rem"></i>'
            : '<i class="bi bi-star text-secondary" style="font-size:.8rem"></i>';
    return html;
}


function mostrarToast(mensaje, tipo = 'success') {
    const toast = document.createElement('div');
    toast.className = `alert alert-${tipo} alert-dismissible fade show position-fixed`;
    toast.style.cssText = 'top:20px;right:20px;z-index:9999;min-width:300px;box-shadow:0 4px 12px rgba(0,0,0,.15)';
    toast.innerHTML = `
        <i class="bi bi-check-circle-fill me-2"></i>${mensaje}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>`;
    document.body.appendChild(toast);
    setTimeout(() => toast.remove(), 4000);
}