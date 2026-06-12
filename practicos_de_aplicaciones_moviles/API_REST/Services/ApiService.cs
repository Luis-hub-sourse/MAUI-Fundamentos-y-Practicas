using API_REST.Models;
using System.Text.Json;

namespace API_REST.Services
{
    public class ApiService
    {
        private readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
        };
        public async Task<List<Post>> ObtenerPostsAsync()
        {
            var response = await _http.GetAsync("posts");
            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Post>>(json);
            }
            return new List<Post>();
        }
    }
}
