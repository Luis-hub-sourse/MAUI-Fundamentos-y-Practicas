using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace API_REST.Models
{
    public class RespuestaUsuarios
    {
        [JsonPropertyName("users")]
        public List<Usuario> Users { get; set; }
    }
}
