namespace SmartMall.API.DTOs
{
    public class ImageUploadResponseDTO
    {
        public string ImageUrl { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}