using API_Proyecto_PrograAvanzadaWeb.Helpers;
using API_Proyecto_PrograAvanzadaWeb.Models;
using API_Proyecto_PrograAvanzadaWeb.Repositories;


namespace API_Proyecto_PrograAvanzadaWeb.Services
{
    public class AuthService
    {
        private readonly AuthRepository _repository;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        public AuthService(AuthRepository repository, EmailService emailService, IConfiguration configuration)
        {
            _repository = repository;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<AuthResponse> Registrar(RegisterRequest request)
        {
            var hash = PasswordHelper.HashPassword(request.Contrasenna);
            var usuarioId = await _repository.RegistrarCuenta(request, hash);

            return new AuthResponse
            {
                Exito = usuarioId > 0,
                Mensaje = usuarioId > 0 ? "Cuenta registrada correctamente." : "No se pudo registrar la cuenta.",
                Usuario_ID = usuarioId,
                NombreCompleto = $"{request.Nombre} {request.Apellidos}",
                CorreoElectronico = request.CorreoElectronico
            };
        }

        public async Task<AuthResponse> Login(LoginRequest request)
        {
            var usuario = await _repository.ObtenerUsuarioPorCorreo(request.CorreoElectronico);

            if (usuario == null)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "El usuario no existe o está inactivo."
                };
            }

            var passwordOk = PasswordHelper.VerifyPassword(request.Contrasenna, usuario.Contrasenna);

            if (!passwordOk)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "Correo o contraseña incorrectos."
                };
            }

            return new AuthResponse
            {
                Exito = true,
                Mensaje = "Inicio de sesión exitoso.",
                Usuario_ID = usuario.Usuario_ID,
                NombreCompleto = $"{usuario.Nombre} {usuario.Apellidos}",
                CorreoElectronico = usuario.Email,
                Rol = usuario.NombreRol
            };
        }

        public async Task<AuthResponse> OlvidoContrasenna(ForgotPasswordRequest request)
        {
            var usuario = await _repository.ValidarCorreo(request.CorreoElectronico);

            if (usuario == null)
            {
                return new AuthResponse
                {
                    Exito = true,
                    Mensaje = "Si el correo existe en el sistema, se enviará un enlace de recuperación."
                };
            }

            string token = Guid.NewGuid().ToString("N");
            DateTime caducaEn = DateTime.Now.AddHours(1);

            int estadoPendiente = 1;
            await _repository.CrearRecuperacionContrasenna(token, caducaEn, usuario.Usuario_ID, estadoPendiente);

            string urlMvc = _configuration["FrontendUrls:MvcUrl"] ?? "https://localhost:7069";
            string enlace = $"{urlMvc}/Usuario/RestablecerContrasenna?token={token}";

            string html = $@"
                <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
                    <h2>Recuperación de contraseña</h2>
                    <p>Hola {usuario.Nombre} {usuario.Apellidos},</p>
                    <p>Se solicitó un restablecimiento de contraseña para su cuenta.</p>
                    <p>Puede restablecerla dando clic en el siguiente enlace:</p>
                    <p>
                        <a href='{enlace}' style='color: #0d6efd; font-weight: bold;'>
                            Restablecer contraseña
                        </a>
                    </p>
                    <p>Este enlace vence el {caducaEn:dd/MM/yyyy hh:mm tt}.</p>
                    <p>Si usted no solicitó este cambio, puede ignorar este correo.</p>
                </div>";

            await _emailService.EnviarCorreoAsync(
                usuario.Email,
                "Recuperación de contraseña",
                html
            );

            return new AuthResponse
            {
                Exito = true,
                Mensaje = "Si el correo existe en el sistema, se enviará un enlace de recuperación."
            };
        }

        public async Task<AuthResponse> RestablecerContrasenna(ResetPasswordRequest request)
        {
            var recuperacion = await _repository.ObtenerRecuperacionPorToken(request.Token);

            if (recuperacion == null)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "El token no es válido."
                };
            }

            if (recuperacion.CaducaEn < DateTime.Now)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "El enlace de recuperación ya venció."
                };
            }

            if (recuperacion.Estado_ID != 1)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "El enlace de recuperación ya fue utilizado o está inactivo."
                };
            }

            var hash = PasswordHelper.HashPassword(request.NuevaContrasenna);

            await _repository.ActualizarContrasenna(recuperacion.Usuario_ID, hash);

            int estadoUsado = 2;
            await _repository.ActualizarEstadoRecuperacion(request.Token, estadoUsado);

            return new AuthResponse
            {
                Exito = true,
                Mensaje = "La contraseña se restableció correctamente."
            };
        }
        public async Task<AuthResponse> CambiarContrasenna(CambiarContrasennaRequest request)
        {
            var usuario = await _repository.ObtenerUsuarioPorId(request.UsuarioId);

            if (usuario == null)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "El usuario no existe."
                };
            }

            var passwordOk = PasswordHelper.VerifyPassword(request.ContrasennaActual, usuario.Contrasenna);

            if (!passwordOk)
            {
                return new AuthResponse
                {
                    Exito = false,
                    Mensaje = "La contraseña actual es incorrecta."
                };
            }

            var hash = PasswordHelper.HashPassword(request.NuevaContrasenna);

            await _repository.ActualizarContrasenna(usuario.Usuario_ID, hash);

            return new AuthResponse
            {
                Exito = true,
                Mensaje = "La contraseña se actualizó correctamente."
            };
        }
    }
}