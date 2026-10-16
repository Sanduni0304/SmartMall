using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodDiningDTO>>> GetFoodDiningStores()
        {
            var dtoList = await _context.FoodDining
                .Include(f => f.Category)
                .Include(f => f.Floor)
                .Include(f => f.MapNode) // 1. INCLUDE THE MAPNODES TABLE
                .Select(f => new FoodDiningDTO
                {
                    Id = f.Id,
                    Name = f.Name,
                    Description = f.Description,
                    ImageUrl = f.ImageUrl,
                    UnitNumber = f.UnitNumber,
                    OpenTime = f.OpenTime,
                    CloseTime = f.CloseTime,
                    HotlineNumber = f.HotlineNumber,
                    FloorId = f.FloorId,
                    CategoryId = f.CategoryId,

                    CategoryName = f.Category != null ? f.Category.Name : "",
                    LocationText = f.Floor != null ? $"{f.Floor.Name} - {f.UnitNumber}" : f.UnitNumber,

                    // 2. MAP THE COORDINATES
                    MapNodeId = f.MapNodeId,
                    MapX = f.MapNode != null ? f.MapNode.X : 0,
                    MapY = f.MapNode != null ? f.MapNode.Y : 0
                })
                .ToListAsync();

            return Ok(dtoList);
        }

        // GET: api/FoodDining/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FoodDiningDTO>> GetFoodDiningStore(int id)
        {
            var foodStore = await _context.FoodDining
                .Include(f => f.Category)
                .Include(f => f.Floor)
                .Include(f => f.MapNode) // 1. INCLUDE THE MAPNODES TABLE
                .FirstOrDefaultAsync(f => f.Id == id);

            if (foodStore == null) return NotFound();

            return Ok(new FoodDiningDTO
            {
                Id = foodStore.Id,
                Name = foodStore.Name,
                Description = foodStore.Description,
                ImageUrl = foodStore.ImageUrl,
                UnitNumber = foodStore.UnitNumber,
                OpenTime = foodStore.OpenTime,
                CloseTime = foodStore.CloseTime,
                HotlineNumber = foodStore.HotlineNumber,
                FloorId = foodStore.FloorId,
                CategoryId = foodStore.CategoryId,

                CategoryName = foodStore.Category != null ? foodStore.Category.Name : "",
                LocationText = foodStore.Floor != null ? $"{foodStore.Floor.Name} - {foodStore.UnitNumber}" : foodStore.UnitNumber,

                // 2. MAP THE COORDINATES
                MapNodeId = foodStore.MapNodeId,
                MapX = foodStore.MapNode != null ? foodStore.MapNode.X : 0,
                MapY = foodStore.MapNode != null ? foodStore.MapNode.Y : 0
            });
        }

        // POST: api/FoodDining
        [HttpPost]
        public async Task<ActionResult<FoodDiningDTO>> PostFoodDiningStore(FoodDiningDTO dto)
        {
            var foodStore = new FoodDining
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                UnitNumber = dto.UnitNumber,
                OpenTime = dto.OpenTime,
                CloseTime = dto.CloseTime,
                HotlineNumber = dto.HotlineNumber,
                FloorId = dto.FloorId,
                CategoryId = dto.CategoryId,
                MapNodeId = dto.MapNodeId // ADDED MAPNODEID
            };

            _context.FoodDining.Add(foodStore);
            await _context.SaveChangesAsync();

            dto.Id = foodStore.Id;

            return CreatedAtAction(nameof(GetFoodDiningStore), new { id = foodStore.Id }, dto);
        }

        // PUT: api/FoodDining/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFoodDiningStore(int id, FoodDiningDTO dto)
        {
            if (id != dto.Id) return BadRequest();

            var foodStore = await _context.FoodDining.FindAsync(id);
            if (foodStore == null) return NotFound();

            foodStore.Name = dto.Name;
            foodStore.Description = dto.Description;
            foodStore.ImageUrl = dto.ImageUrl;
            foodStore.UnitNumber = dto.UnitNumber;
            foodStore.OpenTime = dto.OpenTime;
            foodStore.CloseTime = dto.CloseTime;
            foodStore.HotlineNumber = dto.HotlineNumber;
            foodStore.FloorId = dto.FloorId;
            foodStore.CategoryId = dto.CategoryId;
            foodStore.MapNodeId = dto.MapNodeId; // ADDED MAPNODEID

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/FoodDining/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFoodDiningStore(int id)
        {
            var foodStore = await _context.FoodDining.FindAsync(id);
            if (foodStore == null) return NotFound();

            _context.FoodDining.Remove(foodStore);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}