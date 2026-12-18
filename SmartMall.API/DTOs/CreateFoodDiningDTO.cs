using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs
{
    public class CreateFoodDiningDTO
    {
        [Required(ErrorMessage = "Food outlet name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(2048)]
        public string ImageUrl { get; set; } = string.Empty;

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
        public string OpenTime { get; set; } = string.Empty;

        [StringLength(50)]
        public string CloseTime { get; set; } = string.Empty;

        [StringLength(30)]
        public string HotlineNumber { get; set; } = string.Empty;
    }
}