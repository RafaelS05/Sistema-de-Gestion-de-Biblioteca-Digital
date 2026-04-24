using API_Proyecto_PrograAvanzadaWeb.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class MaterialPrestamoRepository : IMaterialPrestamoRepository
    {
        private readonly string _connectionString;

        public MaterialPrestamoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }


        // RF-09
        public async Task<MaterialPrestamoDTO> SolicitarPrestamoAsync(SolicitarPrestamoDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Usuario_ID", dto.Usuario_ID, DbType.Int32);
            parametros.Add("@Material_Catalogo_ID", dto.Material_Catalogo_ID, DbType.Int32);

            var prestamo = await conexion.QueryFirstOrDefaultAsync<MaterialPrestamoDTO>(
                "[dbo].[sp_SolicitarPrestamo]",
                parametros,
                commandType: CommandType.StoredProcedure
            );

            return prestamo!;
        }


        // RF-10
        public async Task<bool> AprobarPrestamoAsync(AprobarPrestamoDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Prestamo_ID", dto.Material_Prestamo_ID, DbType.Int32);
            parametros.Add("@DiasLimite", dto.DiasLimite ?? 14, DbType.Int32);

            var filasAfectadas = await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_AprobarPrestamo]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return filasAfectadas > 0;
        }


        public async Task<IEnumerable<MaterialPrestamoDTO>> ObtenerPrestamosPorUsuarioAsync(int usuarioId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Usuario_ID", usuarioId, DbType.Int32);

            var resultado = await conexion.QueryAsync<MaterialPrestamoDTO>(
                "[dbo].[sp_ObtenerPrestamosPorUsuario]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<MaterialPrestamoDTO>();
        }


        public async Task<IEnumerable<MaterialPrestamoDTO>> ObtenerTodosPrestamoAsync(int? estadoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Estado_ID", estadoId, DbType.Int32);

            var resultado = await conexion.QueryAsync<MaterialPrestamoDTO>(
                "[dbo].[sp_ObtenerTodosPrestamos]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<MaterialPrestamoDTO>();
        }

        public async Task<bool> RegistrarDevolucionAsync(RegistrarDevolucionDTO dto)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_RegistrarDevolucion", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Material_Prestamo_ID", dto.Material_Prestamo_ID);
            command.Parameters.AddWithValue("@EstadoResultante", dto.EstadoResultante);

            await command.ExecuteNonQueryAsync();
            return true;
        }
    }
}
