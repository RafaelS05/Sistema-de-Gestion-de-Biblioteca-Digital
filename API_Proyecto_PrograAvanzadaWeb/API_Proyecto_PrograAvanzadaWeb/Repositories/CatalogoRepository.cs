using API_Proyecto_PrograAvanzadaWeb.DTOs;
using API_Proyecto_PrograAvanzadaWeb.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly string _connectionString;

        public CatalogoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
        }

        public async Task<IEnumerable<MaterialLibroDTO>> ObtenerCatalogoAsync(int? estadoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Estado_ID", estadoId, DbType.Int32);

            var resultado = await conexion.QueryAsync<MaterialLibroDTO>(
                "[dbo].[sp_ObtenerCatalogo]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<MaterialLibroDTO>();
        }

        public async Task<MaterialLibroDTO?> ObtenerMaterialPorIdAsync(int materialCatalogoId)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", materialCatalogoId, DbType.Int32);

            return await conexion.QueryFirstOrDefaultAsync<MaterialLibroDTO>(
                "[dbo].[sp_ObtenerMaterialPorID]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<int> RegistrarMaterialAsync(RegistrarMaterialDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Codigo", dto.Codigo, DbType.String);
            parametros.Add("@Titulo", dto.Titulo, DbType.String);
            parametros.Add("@Descripcion", dto.Descripcion, DbType.String);
            parametros.Add("@CantidadTotal", dto.CantidadTotal, DbType.Int32);
            parametros.Add("@CantidadDisponible", dto.CantidadDisponible, DbType.Int32);
            parametros.Add("@Categoria_ID", dto.Categoria_ID, DbType.Int32);
            parametros.Add("@Estado_ID", dto.Estado_ID, DbType.Int32);
            parametros.Add("@NombreAutor", dto.NombreAutor, DbType.String);

            return await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_RegistrarMaterial]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<bool> EditarMaterialAsync(EditarMaterialDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", dto.Material_Catalogo_ID, DbType.Int32);
            parametros.Add("@Codigo", dto.Codigo, DbType.String);
            parametros.Add("@Titulo", dto.Titulo, DbType.String);
            parametros.Add("@Descripcion", dto.Descripcion, DbType.String);
            parametros.Add("@CantidadTotal", dto.CantidadTotal, DbType.Int32);
            parametros.Add("@CantidadDisponible", dto.CantidadDisponible, DbType.Int32);
            parametros.Add("@Categoria_ID", dto.Categoria_ID, DbType.Int32);
            parametros.Add("@Estado_ID", dto.Estado_ID, DbType.Int32);
            parametros.Add("@NombreAutor", dto.NombreAutor, DbType.String);

            var filasAfectadas = await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_EditarMaterial]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return filasAfectadas > 0;
        }

        public async Task<bool> CambiarEstadoMaterialAsync(CambiarEstadoDTO dto)
        {
            using var conexion = new SqlConnection(_connectionString);
            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", dto.Material_Catalogo_ID, DbType.Int32);
            parametros.Add("@Estado_ID", dto.Estado_ID, DbType.Int32);

            var filasAfectadas = await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_CambiarEstadoMaterial]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
            return filasAfectadas > 0;
        }

        public async Task<IEnumerable<CategoriaModel>> ObtenerCategoriasAsync()
        {
            using var conexion = new SqlConnection(_connectionString);
            var resultado = await conexion.QueryAsync<CategoriaModel>(
                "[dbo].[sp_ObtenerCategorias]",
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<CategoriaModel>();
        }


        public async Task<IEnumerable<Autor>> ObtenerAutoresAsync()
        {
            using var conexion = new SqlConnection(_connectionString);
            var resultado = await conexion.QueryAsync<Autor>(
                "[dbo].[sp_ObtenerAutores]",
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<Autor>();
        }


        public async Task<IEnumerable<EstadoMaterial>> ObtenerEstadosMaterialAsync()
        {
            using var conexion = new SqlConnection(_connectionString);
            var resultado = await conexion.QueryAsync<EstadoMaterial>(
                "[dbo].[sp_ObtenerEstadosMaterial]",
                commandType: CommandType.StoredProcedure
            );
            return resultado ?? Enumerable.Empty<EstadoMaterial>();
        }
    }
}
