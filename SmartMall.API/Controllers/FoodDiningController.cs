using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.DTOs;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodDiningController : ControllerBase
    {
        private readonly FoodDiningService _foodDiningService;

        public FoodDiningController(
            FoodDiningService foodDiningService)
        {
            _foodDiningService = foodDiningService;
        }

        // GET: api/FoodDining

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FoodDiningDTO>>>
            GetFoodDiningStores()
        {
            var foodOutlets =
                await _foodDiningService.GetAllAsync();

            return Ok(foodOutlets);
        }

        // GET: api/FoodDining/5

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<FoodDiningDTO>>
            GetFoodDiningStore(int id)
        {
            var foodOutlet =
                await _foodDiningService.GetByIdAsync(id);

            if (foodOutlet == null)
            {
                return NotFound(new
                {
                    message = "Food outlet not found."
                });
            }

            return Ok(foodOutlet);
        }

        // POST: api/FoodDining

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<FoodDiningDTO>>
            PostFoodDiningStore(CreateFoodDiningDTO dto)
        {
            var validationError =
                await _foodDiningService.ValidateAsync(dto);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var foodOutlet =
                await _foodDiningService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetFoodDiningStore),
                new { id = foodOutlet.Id },
                foodOutlet);
        }

        // PUT: api/FoodDining/5

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            UpdateFoodDiningStore(
                int id,
                UpdateFoodDiningDTO dto)
        {
            var existingFoodOutlet =
                await _foodDiningService.GetByIdAsync(id);

            if (existingFoodOutlet == null)
            {
                return NotFound(new
                {
                    message = "Food outlet not found."
                });
            }

            var validationError =
                await _foodDiningService.ValidateAsync(
                    dto,
                    id);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var updatedFoodOutlet =
                await _foodDiningService.UpdateAsync(
                    id,
                    dto);

            if (updatedFoodOutlet == null)
            {
                return NotFound(new
                {
                    message = "Food outlet not found."
                });
            }

            return NoContent();
        }

        // DELETE: api/FoodDining/5

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            DeleteFoodDiningStore(int id)
        {
            var existingFoodOutlet =
                await _foodDiningService.GetByIdAsync(id);

            if (existingFoodOutlet == null)
            {
                return NotFound(new
                {
                    message = "Food outlet not found."
                });
            }

            var hasPromotions =
                await _foodDiningService.HasPromotionsAsync(id);

            if (hasPromotions)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this food outlet because it has related promotions."
                });
            }

            try
            {
                var deleted =
                    await _foodDiningService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Food outlet not found."
                    });
                }

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message =
                        "Unable to delete this food outlet. Check related records."
                });
            }
        }
    }
}