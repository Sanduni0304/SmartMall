using System.ComponentModel.DataAnnotations;

namespace SmartMall.API.DTOs
{
    public class UpdateCategoryDTO
    {
        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category type is required.")]
        [StringLength(100)]
        [RegularExpression(
    "^(Shop|Food|Entertainment)$",
    ErrorMessage = "Category type must be Shop, Food or Entertainment."
)]
        public string CategoryType { get; set; } = string.Empty;
    }
}