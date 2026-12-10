using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs.Admin
{
    public class UpdateAdminStatusDTO
    {
        [Required]
        public bool? IsActive { get; set; }
    }
}