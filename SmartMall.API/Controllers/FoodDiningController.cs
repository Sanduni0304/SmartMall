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
        // This sends the data to your WPF Kiosk
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FoodDiningDTO>>> GetFoodDiningStores()
        {
            var foodStores = await _context.FoodDining
                .Include(f => f.Category)
                .Include(f => f.Floor)
                .ToListAsync();

            var dtoList = foodStores.Select(f => new FoodDiningDTO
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

                // Formats the text nicely for the frontend Kiosk UI
                CategoryName = f.Category?.Name ?? "",
                LocationText = f.Floor != null ? $"{f.Floor.Name} • {f.UnitNumber}" : f.UnitNumber
            }).ToList();

            return Ok(dtoList);
        }

        // POST: api/FoodDining
        // This allows you to add new restaurants via Swagger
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
                CategoryId = dto.CategoryId
            };

            _context.FoodDining.Add(foodStore);
            await _context.SaveChangesAsync();

            dto.Id = foodStore.Id;

            return CreatedAtAction(nameof(GetFoodDiningStores), new { id = foodStore.Id }, dto);
        }
    }
}