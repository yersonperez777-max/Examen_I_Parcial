using SQLite;
using PM2Examen.Models;

namespace PM2Examen.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _conexion;

        private async Task<SQLiteAsyncConnection> GetConexionAsync()
        {
            if (_conexion != null)
                return _conexion;

            string rutaBD = Path.Combine(FileSystem.AppDataDirectory, "sitios.db3");
            _conexion = new SQLiteAsyncConnection(rutaBD);
            await _conexion.CreateTableAsync<Sitio>();
            return _conexion;
        }

        public async Task<List<Sitio>> ObtenerSitiosAsync()
        {
            var db = await GetConexionAsync();
            return await db.Table<Sitio>().ToListAsync();
        }

        public async Task<int> GuardarSitioAsync(Sitio sitio)
        {
            var db = await GetConexionAsync();
            return await db.InsertAsync(sitio);
        }

        public async Task<int> EliminarSitioAsync(Sitio sitio)
        {
            var db = await GetConexionAsync();
            return await db.DeleteAsync(sitio);
        }
    }
}
