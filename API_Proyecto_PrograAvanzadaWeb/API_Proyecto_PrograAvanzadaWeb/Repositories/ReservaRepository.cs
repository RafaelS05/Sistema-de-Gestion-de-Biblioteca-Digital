using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly string _connectionString;

        public ReservaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        public async Task<int> RegistrarReservaAsync(RegistrarReservaDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", dto.Material_Catalogo_ID, DbType.Int32);
            parametros.Add("@Usuario_ID", dto.Usuario_ID, DbType.Int32);

            return await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_RegistrarReserva]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<ReservaDTO>> ObtenerReservasPorUsuarioAsync(int usuarioId, int? estadoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Usuario_ID", usuarioId, DbType.Int32);
            parametros.Add("@Estado_ID", estadoId, DbType.Int32);

            var resultado = await conexion.QueryAsync<ReservaDTO>(
                "[dbo].[sp_ObtenerReservasPorUsuario]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<ReservaDTO>();
        }

        public async Task<IEnumerable<ReservaDTO>> ObtenerTodasReservasAsync(int? estadoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Estado_ID", estadoId, DbType.Int32);

            var resultado = await conexion.QueryAsync<ReservaDTO>(
                "[dbo].[sp_ObtenerTodasReservas]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<ReservaDTO>();
        }

        public async Task<ReservaDTO?> ObtenerReservaPorIdAsync(int reservaId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Reserva_ID", reservaId, DbType.Int32);

            return await conexion.QueryFirstOrDefaultAsync<ReservaDTO>(
                "[dbo].[sp_ObtenerReservaPorID]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> CambiarEstadoReservaAsync(CambiarEstadoReservaDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Reserva_ID", dto.Reserva_ID, DbType.Int32);
            parametros.Add("@Estado_ID", dto.Estado_ID, DbType.Int32);

            var filasAfectadas = await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_CambiarEstadoReserva]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return filasAfectadas > 0;
        }

        public async Task<IEnumerable<ReservaDTO>> ObtenerReservasPendientesPorMaterialAsync(int materialCatalogoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", materialCatalogoId, DbType.Int32);

            var resultado = await conexion.QueryAsync<ReservaDTO>(
                "[dbo].[sp_ObtenerReservasPendientesPorMaterial]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<ReservaDTO>();
        }

        public async Task<IEnumerable<EstadoReserva>> ObtenerEstadosReservaAsync()
        {
            using var conexion = new SqlConnection(_connectionString);
            var resultado = await conexion.QueryAsync<EstadoReserva>(
                "[dbo].[sp_ObtenerEstadosReserva]",
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<EstadoReserva>();
        }
    }
}