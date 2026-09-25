using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodDiningController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FoodDiningController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/FoodDining
        // Returns all Food & Dining stores with their shop information.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodDiningDTO>>> GetFoodDining()
        {
            var diningStores = await _context.DiningStores
                .Include(d => d.Shop)
                    .ThenInclude(s => s!.Category)
                .Include(d => d.Shop)
                    .ThenInclude(s => s!.Floor)
                .Select(d => new FoodDiningDTO
                {
                    Id = d.Shop!.Id,
                    Name = d.Shop.Name,
                    Description = d.Shop.Description,

                    Category = d.Shop.Category != null
                        ? d.Shop.Category.Name
                        : string.Empty,

                    FloorId = d.Shop.FloorId,

                    FloorName = d.Shop.Floor != null
                        ? d.Shop.Floor.Name
                        : string.Empty,

                    // Use the existing Floor level when available.
                    FloorLevel = d.Shop.Floor != null
                        ? d.Shop.Floor.Level
                        : 0,

                    Cuisine = d.Cuisine,
                    OpeningTime = d.OpeningTime,
                    ClosingTime = d.ClosingTime,
                    Hotline = d.Hotline,
                    UnitNumber = d.UnitNumber,
                    LogoPath = d.LogoPath,
                    MapNodeId = d.MapNodeId
                })
                .ToListAsync();

            return Ok(diningStores);
        }

        // POST: api/FoodDining
        // Creates a Shop together with its Food & Dining information.
        [HttpPost]
        public async Task<ActionResult<FoodDiningDTO>> CreateFoodDining(
            CreateFoodDiningDTO dto)
        {
            // Check whether the selected floor exists.
            var floorExists = await _context.Floors
                .AnyAsync(f => f.Id == dto.FloorId);

            if (!floorExists)
            {
                return BadRequest("The selected floor does not exist.");
            }

            // Check whether the selected category exists.
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
            {
                return BadRequest("The selected category does not exist.");
            }

            // Create the general Shop record.
            var shop = new Shop
            {
                Name = dto.Name,
                Description = dto.Description,
                FloorId = dto.FloorId,
                CategoryId = dto.CategoryId
            };

            // Create the Food & Dining-specific information.
            // The ShopId will be generated automatically by EF Core
            // when the related Shop is saved.
            var diningStore = new DiningStore
            {
                Shop = shop,
                Cuisine = dto.Cuisine,
                OpeningTime = dto.OpeningTime,
                ClosingTime = dto.ClosingTime,
                Hotline = dto.Hotline,
                UnitNumber = dto.UnitNumber,
                LogoPath = dto.LogoPath,
                MapNodeId = dto.MapNodeId
            };

            // Add both related objects to the EF Core change tracker.
            _context.Shops.Add(shop);
            _context.DiningStores.Add(diningStore);

            // Save both records together.
            // EF Core determines the correct insert order and
            // automatically uses the generated Shop ID for DiningStore.
            await _context.SaveChangesAsync();

            // Load the related Category and Floor information
            // so the API response contains their actual names.
            var createdShop = await _context.Shops
                .Include(s => s.Category)
                .Include(s => s.Floor)
                .FirstAsync(s => s.Id == shop.Id);

            // Create the response DTO with complete information.
            var result = new FoodDiningDTO
            {
                Id = createdShop.Id,
                Name = createdShop.Name,
                Description = createdShop.Description,

                Category = createdShop.Category != null
                    ? createdShop.Category.Name
                    : string.Empty,

                FloorId = createdShop.FloorId,

                FloorName = createdShop.Floor != null
                    ? createdShop.Floor.Name
                    : string.Empty,

                FloorLevel = createdShop.Floor != null
                    ? createdShop.Floor.Level
                    : 0,

                Cuisine = diningStore.Cuisine,
                OpeningTime = diningStore.OpeningTime,
                ClosingTime = diningStore.ClosingTime,
                Hotline = diningStore.Hotline,
                UnitNumber = diningStore.UnitNumber,
                LogoPath = diningStore.LogoPath,
                MapNodeId = diningStore.MapNodeId
            };

            return Ok(result);
        }
    }
}
