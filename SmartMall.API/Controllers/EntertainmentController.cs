using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.DTOs;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntertainmentController : ControllerBase
    {
        private readonly EntertainmentService
            _entertainmentService;

        public EntertainmentController(
            EntertainmentService entertainmentService)
        {
            _entertainmentService = entertainmentService;
        }

        // GET: api/Entertainment

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<EntertainmentDTO>>>
            GetEntertainment()
        {
            var entertainment =
                await _entertainmentService.GetAllAsync();

            return Ok(entertainment);
        }

        // GET: api/Entertainment/5

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<EntertainmentDTO>>
            GetEntertainment(int id)
        {
            var entertainment =
                await _entertainmentService.GetByIdAsync(id);

            if (entertainment == null)
            {
                return NotFound(new
                {
                    message = "Entertainment venue not found."
                });
            }

            return Ok(entertainment);
        }

        // POST: api/Entertainment

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<EntertainmentDTO>>
            PostEntertainment(CreateEntertainmentDTO dto)
        {
            var validationError =
                await _entertainmentService.ValidateAsync(dto);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var entertainment =
                await _entertainmentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetEntertainment),
                new { id = entertainment.Id },
                entertainment);
        }

        // PUT: api/Entertainment/5

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> UpdateEntertainment(
            int id,
            UpdateEntertainmentDTO dto)
        {
            var existingEntertainment =
                await _entertainmentService.GetByIdAsync(id);

            if (existingEntertainment == null)
            {
                return NotFound(new
                {
                    message = "Entertainment venue not found."
                });
            }

            var validationError =
                await _entertainmentService.ValidateAsync(
                    dto,
                    id);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var updatedEntertainment =
                await _entertainmentService.UpdateAsync(
                    id,
                    dto);

            if (updatedEntertainment == null)
            {
                return NotFound(new
                {
                    message = "Entertainment venue not found."
                });
            }

            return NoContent();
        }

        // DELETE: api/Entertainment/5

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            DeleteEntertainment(int id)
        {
            var existingEntertainment =
                await _entertainmentService.GetByIdAsync(id);

            if (existingEntertainment == null)
            {
                return NotFound(new
                {
                    message = "Entertainment venue not found."
                });
            }

            var hasPromotions =
                await _entertainmentService
                    .HasPromotionsAsync(id);

            if (hasPromotions)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this entertainment venue because it has related promotions."
                });
            }

            try
            {
                var deleted =
                    await _entertainmentService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message =
                            "Entertainment venue not found."
                    });
                }

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message =
                        "Unable to delete this entertainment venue. Check related records."
                });
            }
        }
    }
}