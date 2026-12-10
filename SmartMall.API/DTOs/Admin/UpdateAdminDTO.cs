using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs.Admin
{
    public class UpdateAdminDTO
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}