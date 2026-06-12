using API_REST.Models;
using System.Text.Json;

namespace API_REST.Services
{
    public class ApiUsuarioService
    {
        private readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://dummyjson.com/")
        };
        public async Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            var response = await _http.GetAsync("users");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                var resultado = JsonSerializer.Deserialize<RespuestaUsuarios>(json);
                return resultado.Users;
            }
            return new List<Usuario>();
        }
    }
}
