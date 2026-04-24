using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class ResenaRepository
    {
        private readonly string _connectionString;

        public ResenaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró 'DefaultConnection'.");
        }

        // Registra reseña
        public async Task<int> RegistrarResenaAsync(RegistrarResenaDTO dto)
        {
            using var con = new SqlConnection(_connectionString);
            var p = new DynamicParameters();
            p.Add("@Calificacion", dto.Calificacion, DbType.Int32);
            p.Add("@Comentario", dto.Comentario, DbType.String);
            p.Add("@Usuario_ID", dto.Usuario_ID, DbType.Int32);
            p.Add("@Material_Catalogo_ID", dto.Material_Catalogo_ID, DbType.Int32);

            return await con.ExecuteScalarAsync<int>(
                "[dbo].[sp_RegistrarResena]", p, commandType: CommandType.StoredProcedure);
        }

        // Reseñas aprobadas
        public async Task<IEnumerable<Resena>> ObtenerResenasPorMaterialAsync(int materialId, bool soloAprobadas = true)
        {
            using var con = new SqlConnection(_connectionString);
            var p = new DynamicParameters();
            p.Add("@Material_Catalogo_ID", materialId, DbType.Int32);
            p.Add("@SoloAprobadas", soloAprobadas ? 1 : 0, DbType.Byte);

            return await con.QueryAsync<Resena>(
                "[dbo].[sp_ObtenerResenasPorMaterial]", p, commandType: CommandType.StoredProcedure);
        }

        // reseñas pendientes
        public async Task<IEnumerable<Resena>> ObtenerResenasPendientesAsync()
        {
            using var con = new SqlConnection(_connectionString);
            return await con.QueryAsync<Resena>(
                "[dbo].[sp_ObtenerResenasPendientes]", commandType: CommandType.StoredProcedure);
        }

        // Aprueba o rechaza
        public async Task<bool> ModerarResenaAsync(ModerarResenaDTO dto)
        {
            using var con = new SqlConnection(_connectionString);
            var p = new DynamicParameters();
            p.Add("@Resena_ID", dto.Resena_ID, DbType.Int32);
            p.Add("@Estado_ID", dto.Estado_ID, DbType.Int32);

            var filas = await con.ExecuteScalarAsync<int>(
                "[dbo].[sp_ModerarResena]", p, commandType: CommandType.StoredProcedure);
            return filas > 0;
        }
    }
}
