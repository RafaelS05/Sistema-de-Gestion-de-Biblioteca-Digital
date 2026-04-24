using API_Proyecto_PrograAvanzadaWeb.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class AuthRepository
    {
        private readonly IConfiguration _configuration;

        public AuthRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                                   ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");

            return new SqlConnection(connectionString);
        }

        public async Task<int> RegistrarCuenta(RegisterRequest request, string passwordHash)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_RegistrarCuenta",
                new
                {
                    request.Nombre,
                    request.Apellidos,
                    CorreoElectronico = request.CorreoElectronico,
                    Contrasenna = passwordHash
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<UsuarioResponse?> ObtenerUsuarioPorCorreo(string correo)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<UsuarioResponse>(
                "sp_IniciarSesion",
                new { CorreoElectronico = correo },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<UsuarioResponse?> ValidarCorreo(string correo)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<UsuarioResponse>(
                "sp_ValidarCorreo",
                new { CorreoElectronico = correo },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task ActualizarContrasenna(int usuarioId, string passwordHash)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "sp_ActualizarContrasenna",
                new
                {
                    Usuario_ID = usuarioId,
                    Contrasenna = passwordHash
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task CrearRecuperacionContrasenna(string token, DateTime caducaEn, int usuarioId, int estadoId)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "sp_CrearRecuperacionContrasenna",
                new
                {
                    Token = token,
                    CaducaEn = caducaEn,
                    Usuario_ID = usuarioId,
                    Estado_ID = estadoId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<RecuperacionContrasennaResponse?> ObtenerRecuperacionPorToken(string token)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<RecuperacionContrasennaResponse>(
                "sp_ObtenerRecuperacionPorToken",
                new { Token = token },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task ActualizarEstadoRecuperacion(string token, int estadoId)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "sp_ActualizarEstadoRecuperacion",
                new
                {
                    Token = token,
                    Estado_ID = estadoId
                },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<UsuarioResponse> ObtenerUsuarioPorId(int usuarioId)
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();
            parameters.Add("@Usuario_ID", usuarioId);

            return await connection.QueryFirstOrDefaultAsync<UsuarioResponse>(
                "sp_ObtenerUsuarioPorId",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}