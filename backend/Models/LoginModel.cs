using System.Text.Json.Serialization;

namespace subscription_booking_app.backend.Models
{
    public class LoginModel
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
        
        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;
    }
}
