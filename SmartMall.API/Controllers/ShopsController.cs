using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShopsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Shops
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopDTO>>> GetShops()
        {
            var shops = await _context.Shops
                .Select(s => new ShopDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    FloorId = s.FloorId,
                    CategoryId = s.CategoryId
                })
                .ToListAsync();

            return Ok(shops);
        }

        // POST: api/Shops
        [HttpPost]
        public async Task<ActionResult<ShopDTO>> CreateShop(ShopDTO shopDto)
        {
            var shop = new Shop
            {
                Name = shopDto.Name,
                Description = shopDto.Description,
                FloorId = shopDto.FloorId,
                CategoryId = shopDto.CategoryId
            };

            _context.Shops.Add(shop);
            await _context.SaveChangesAsync();

            shopDto.Id = shop.Id;

            return CreatedAtAction(nameof(GetShops), new { id = shop.Id }, shopDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShopDTO>> GetShop(int id)
        {
            var shop = await _context.Shops.FindAsync(id);
            if (shop == null) return NotFound();

            return Ok(new ShopDTO
            {
                Id = shop.Id,
                Name = shop.Name,
                Description = shop.Description,
                FloorId = shop.FloorId,
                CategoryId = shop.CategoryId
            });
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShop(int id, ShopDTO shopDto)
        {
            if (id != shopDto.Id) return BadRequest();

            var shop = await _context.Shops.FindAsync(id);
            if (shop == null) return NotFound();

            shop.Name = shopDto.Name;
            shop.Description = shopDto.Description;
            shop.FloorId = shopDto.FloorId;
            shop.CategoryId = shopDto.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShop(int id)
        {
            var shop = await _context.Shops.FindAsync(id);
            if (shop == null) return NotFound();

            _context.Shops.Remove(shop);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}