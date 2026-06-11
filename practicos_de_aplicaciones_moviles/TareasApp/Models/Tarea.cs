using SQLite;
namespace TareasApp.Models
{
    public class Tarea
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [NotNull]
        public string Titulo { get; set; }
        public bool Completada { get; set; }
    }
}
