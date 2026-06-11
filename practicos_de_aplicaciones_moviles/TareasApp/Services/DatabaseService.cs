using SQLite;
using TareasApp.Models;

namespace TareasApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "tareas.db");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Tarea>().Wait();
        }
        // Obtener todas las tareas
        public async Task<List<Tarea>> ObtenerTareasAsync()
        {
            return await _database.Table<Tarea>().ToListAsync();
        }
        // Agregar una tarea
        public async Task AgregarTareaAsync(Tarea tarea)
        {
            await _database.InsertAsync(tarea);
        }
        // Actualizar una tarea (marcar como completada)
        public async Task ActualizarTareaAsync(Tarea tarea)
        {
            await _database.UpdateAsync(tarea);
        }
        // Eliminar una tarea
        public async Task EliminarTareaAsync(Tarea tarea)
        {
            await _database.DeleteAsync(tarea);
        }
    }
}