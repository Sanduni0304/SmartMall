using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMall.API.DTOs;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class ImagesController : ControllerBase
    {
        private readonly ImageStorageService _imageStorageService;

        private readonly ILogger<ImagesController> _logger;

        public ImagesController(
            ImageStorageService imageStorageService,
            ILogger<ImagesController> logger)
        {
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        // POST: api/Images/upload
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6_000_000)]
        [RequestFormLimits(
            MultipartBodyLengthLimit = 6_000_000)]
        public async Task<ActionResult<ImageUploadResponseDTO>>
            UploadImage(
                IFormFile file,
                [FromForm] string folder,
                CancellationToken cancellationToken)
        {
            try
            {
                var result =
                    await _imageStorageService.UploadAsync(
                        file,
                        folder,
                        cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(
                    ex,
                    "Image storage configuration error.");

                return StatusCode(500, new
                {
                    message = "Image storage is not configured."
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Image upload failed.");

                return StatusCode(502, new
                {
                    message = "Unable to upload image to storage."
                });
            }
        }
    }
}