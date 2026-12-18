using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.DTOs;
using SmartMall.API.Services;
using Npgsql;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly ShopService _shopService;

        public ShopsController(ShopService shopService)
        {
            _shopService = shopService;
        }

        // GET: api/Shops
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<ShopDTO>>>
            GetShops()
        {
            var shops = await _shopService.GetAllAsync();

            return Ok(shops);
        }

        // GET: api/Shops/5
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ShopDTO>>
            GetShop(int id)
        {
            var shop = await _shopService.GetByIdAsync(id);

            if (shop == null)
            {
                return NotFound(new
                {
                    message = "Shop not found."
                });
            }

            return Ok(shop);
        }

        // POST: api/Shops
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<ShopDTO>>
            CreateShop(CreateShopDTO dto)
        {
            var validationError =
                await _shopService.ValidateAsync(dto);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var shop = await _shopService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetShop),
                new { id = shop.Id },
                shop
            );
        }

        // PUT: api/Shops/5
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            UpdateShop(int id, UpdateShopDTO dto)
        {
            if (dto.Id.HasValue && dto.Id.Value != id)
            {
                return BadRequest(new
                {
                    message = "Shop ID does not match."
                });
            }

            var existingShop =
                await _shopService.GetByIdAsync(id);

            if (existingShop == null)
            {
                return NotFound(new
                {
                    message = "Shop not found."
                });
            }

            var validationError =
                await _shopService.ValidateAsync(dto, id);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var shop =
                await _shopService.UpdateAsync(id, dto);

            if (shop == null)
            {
                return NotFound(new
                {
                    message = "Shop not found."
                });
            }

            return NoContent();
        }

        // DELETE: api/Shops/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult>
            DeleteShop(int id)
        {
            var shop = await _shopService.GetByIdAsync(id);

            if (shop == null)
            {
                return NotFound(new
                {
                    message = "Shop not found."
                });
            }

            // Prevent deleting shops with promotions
            var hasPromotions =
                await _shopService.HasPromotionsAsync(id);

            if (hasPromotions)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this shop because it has associated promotions."
                });
            }

            try
            {
                var deleted =
                    await _shopService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Shop not found."
                    });
                }

                return NoContent();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg &&
                      pg.SqlState ==
                      PostgresErrorCodes.ForeignKeyViolation)
            {
                return Conflict(new
                {
                    message =
                        "Cannot delete this shop because other records reference it."
                });
            }
        }
    }
}