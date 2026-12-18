using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs
{
    public class CreateEntertainmentDTO
    {
        [Required(ErrorMessage = "Entertainment name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(2048)]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Unit number is required.")]
        [StringLength(50)]
        public string UnitNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid floor.")]
        public int FloorId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid category.")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue)]
        public int? MapNodeId { get; set; }

        [StringLength(50)]
        public string? OpenTime { get; set; }

        [StringLength(50)]
        public string? CloseTime { get; set; }

        [StringLength(30)]
        public string Hotline { get; set; } = string.Empty;
    }
}