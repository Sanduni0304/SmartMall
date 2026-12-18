using System.Net.Http.Headers;
using SmartMall.API.DTOs;

namespace SmartMall.API.Services
{
    public class ImageStorageService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImageStorageService> _logger;

        private const long MaxFileSize = 5_000_000;

        private static readonly HashSet<string> AllowedFolders =
            new(StringComparer.Ordinal)
            {
                "shops",
                "food-dining",
                "entertainment",
                "facilities",
                "promotions"
            };

        public ImageStorageService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<ImageStorageService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ImageUploadResponseDTO> UploadAsync(
            IFormFile file,
            string folder,
            CancellationToken cancellationToken = default)
        {
            // 1. Validate file
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException(
                    "Please select an image.");
            }

            if (file.Length > MaxFileSize)
            {
                throw new ArgumentException(
                    "Image size must not exceed 5 MB.");
            }

            // 2. Validate folder
            if (string.IsNullOrWhiteSpace(folder))
            {
                throw new ArgumentException(
                    "Image folder is required.");
            }

            folder = folder.Trim().ToLowerInvariant();

            if (!AllowedFolders.Contains(folder))
            {
                throw new ArgumentException(
                    "Invalid image folder.");
            }

            // 3. Validate image extension
            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var contentType = extension switch
            {
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",

                _ => throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WebP images are allowed.")
            };

            // 4. Validate image signature
            if (!await HasValidImageSignatureAsync(
                    file,
                    extension,
                    cancellationToken))
            {
                throw new ArgumentException(
                    "The selected file is not a valid image.");
            }

            // 5. Read Supabase configuration
            var supabaseUrl =
                _configuration["Supabase:Url"]?.TrimEnd('/');

            var serviceRoleKey =
                _configuration["Supabase:ServiceRoleKey"]?.Trim();

            var bucketName =
                _configuration["Supabase:BucketName"];

            if (string.IsNullOrWhiteSpace(supabaseUrl) ||
                string.IsNullOrWhiteSpace(serviceRoleKey) ||
                string.IsNullOrWhiteSpace(bucketName))
            {
                throw new InvalidOperationException(
                    "Supabase Storage is not configured.");
            }

            // 6. Generate unique file name
            var fileName = $"{Guid.NewGuid():N}{extension}";

            var filePath = $"{folder}/{fileName}";

            // 7. Build upload URL
            var uploadUrl =
                $"{supabaseUrl}/storage/v1/object/" +
                $"{bucketName}/{filePath}";

            // 8. Read image stream
            await using var stream = file.OpenReadStream();

            using var content = new StreamContent(stream);

            content.Headers.ContentType =
                new MediaTypeHeaderValue(contentType);

            content.Headers.ContentLength = file.Length;

            // 9. Create Supabase request
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                uploadUrl);

            // Supabase API key
            request.Headers.Add(
                "apikey",
                serviceRoleKey);

            // Supabase Authorization header
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    serviceRoleKey);

            // Do not overwrite existing images
            request.Headers.Add("x-upsert", "false");

            request.Content = content;

            // 10. Upload image
            using var response =
                await _httpClient.SendAsync(
                    request,
                    cancellationToken);

            // Handle Supabase errors
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                Console.WriteLine(
                    "========== SUPABASE ERROR ==========");

                Console.WriteLine(
                    $"Status Code: {(int)response.StatusCode}");

                Console.WriteLine(
                    $"Response: {errorBody}");

                Console.WriteLine(
                    "====================================");

                throw new HttpRequestException(
                    "Unable to upload image to Supabase Storage.");
            }

            // 11. Generate public image URL
            var publicUrl =
                $"{supabaseUrl}/storage/v1/object/public/" +
                $"{bucketName}/{filePath}";

            _logger.LogInformation(
                "Image uploaded successfully: {FilePath}",
                filePath);

            // 12. Return result
            return new ImageUploadResponseDTO
            {
                ImageUrl = publicUrl,
                FileName = fileName,
                FilePath = filePath,
                Message = "Image uploaded successfully."
            };
        }

        private static async Task<bool>
            HasValidImageSignatureAsync(
                IFormFile file,
                string extension,
                CancellationToken cancellationToken)
        {
            await using var stream = file.OpenReadStream();

            var header = new byte[12];

            var bytesRead = await stream.ReadAtLeastAsync(
                header.AsMemory(),
                12,
                false,
                cancellationToken);

            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".png" =>
                    bytesRead >= 8 &&
                    header[0] == 0x89 &&
                    header[1] == 0x50 &&
                    header[2] == 0x4E &&
                    header[3] == 0x47 &&
                    header[4] == 0x0D &&
                    header[5] == 0x0A &&
                    header[6] == 0x1A &&
                    header[7] == 0x0A,

                ".webp" =>
                    bytesRead >= 12 &&
                    header[0] == (byte)'R' &&
                    header[1] == (byte)'I' &&
                    header[2] == (byte)'F' &&
                    header[3] == (byte)'F' &&
                    header[8] == (byte)'W' &&
                    header[9] == (byte)'E' &&
                    header[10] == (byte)'B' &&
                    header[11] == (byte)'P',

                _ => false
            };
        }
    }
}