using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs.Auth
{
    public class LoginRequestDTO
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}