using System.Text.Json.Serialization;

namespace API_REST.Models
{
    public class Usuario
    {
        [JsonPropertyName("firstName")]
        public string Nombre { get; set; }
        [JsonPropertyName("lastName")]
        public string Apellido { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
        [JsonPropertyName("image")]
        public string Avatar { get; set; }
    }
}
