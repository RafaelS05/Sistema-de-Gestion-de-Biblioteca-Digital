function abrirModalModerar(resenaId, estadoId, usuario, comentario, material) {
const esAprobar = estadoId === 1;

document.getElementById('moderarResenaId').value = resenaId;
document.getElementById('moderarEstadoId').value = estadoId;

document.getElementById('modalModerarHeader').className =
    `modal-header text-white ${esAprobar ? 'bg-success' : 'bg-danger'}`;

document.getElementById('modalModerarTitulo').innerHTML = esAprobar
    ? '<i class="bi bi-check-circle me-2"></i>Aprobar reseña'
    : '<i class="bi bi-x-circle me-2"></i>Rechazar reseña';

document.getElementById('modalModerarMaterial').textContent = material;
document.getElementById('modalModerarUsuario').textContent = usuario;
document.getElementById('modalModerarComentario').textContent = comentario;

document.getElementById('modalModerarPregunta').textContent = esAprobar
    ? '¿Aprobás esta reseña? Quedará visible públicamente.'
    : '¿Rechazás esta reseña? No será visible para los usuarios.';

const btn = document.getElementById('btnConfirmarModerar');
btn.className = `btn ${esAprobar ? 'btn-success' : 'btn-danger'}`;
btn.innerHTML = esAprobar
    ? '<i class="bi bi-check-lg me-1"></i>Sí, aprobar'
    : '<i class="bi bi-x-lg me-1"></i>Sí, rechazar';

new bootstrap.Modal(document.getElementById('modalModerar')).show();
}