using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs
{
    public class CreateFacilityDTO
    {
        [Required(ErrorMessage = "Facility name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2048)]
        public string IconUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a floor.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid floor.")]
        public int? FloorId { get; set; }

        [Range(1, int.MaxValue)]
        public int? MapNodeId { get; set; }
    }
}
