using API_Proyecto_PrograAvanzadaWeb.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograAvanzadaWeb.Repositories
{
    public class ImagenRepository
    {
        private readonly string _connectionString;

        public ImagenRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se encontró 'DefaultConnection'.");
        }


        // Registra la ruta de imagen en la BD
        public async Task<int> RegistrarImagenAsync(string rutaImagen, string nombreOriginal, int materialId)
        {
            using var conexion = new SqlConnection(_connectionString);

            var parametros = new DynamicParameters();
            parametros.Add("@RutaImagen", rutaImagen, DbType.String);
            parametros.Add("@NombreOriginal", nombreOriginal, DbType.String);
            parametros.Add("@Material_Catalogo_ID", materialId, DbType.Int32);

            return await conexion.ExecuteScalarAsync<int>(
                "[dbo].[sp_RegistrarImagen]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }


        // Obtiene todas las imágenes activas de un material
        public async Task<IEnumerable<MaterialImagen>> ObtenerImagenesPorMaterialAsync(int materialId)
        {
            using var conexion = new SqlConnection(_connectionString);

            var parametros = new DynamicParameters();
            parametros.Add("@Material_Catalogo_ID", materialId, DbType.Int32);

            var resultado = await conexion.QueryAsync<MaterialImagen>(
                "[dbo].[sp_ObtenerImagenesPorMaterial]",
                parametros,
                commandType: CommandType.StoredProcedure
            );

            return resultado ?? Enumerable.Empty<MaterialImagen>();
        }


        // Obtener una imagen por ID
        public async Task<MaterialImagen?> ObtenerImagenPorIdAsync(int imagenId)
        {
            using var conexion = new SqlConnection(_connectionString);

            var parametros = new DynamicParameters();
            parametros.Add("@Imagen_ID", imagenId, DbType.Int32);

            return await conexion.QueryFirstOrDefaultAsync<MaterialImagen>(
                "[dbo].[sp_ObtenerImagenPorID]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<string?> EliminarImagenAsync(int imagenId)
        {
            using var conexion = new SqlConnection(_connectionString);

            var parametros = new DynamicParameters();
            parametros.Add("@Imagen_ID", imagenId, DbType.Int32);

            // El SP retorna la ruta del archivo eliminado
            return await conexion.ExecuteScalarAsync<string>(
                "[dbo].[sp_EliminarImagen]",
                parametros,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
