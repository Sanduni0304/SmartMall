using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntertainmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EntertainmentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Entertainment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EntertainmentDTO>>> GetEntertainment()
        {
            var list = await _context.Entertainment
                .Include(e => e.Category)
                .Include(e => e.Floor)
                .Select(e => new EntertainmentDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    ImageUrl = e.ImageUrl,
                    Hours = $"{e.OpenTime} - {e.CloseTime}",
                    Hotline = e.Hotline,
                    Description = e.Description,
                    CategoryId = e.CategoryId ?? 0,
                    FloorId = e.FloorId ?? 0,
                    Category = e.Category != null ? new CategoryDTO
                    {
                        Id = e.Category.Id,
                        Name = e.Category.Name
                    } : null,
                    Floor = e.Floor != null ? new FloorDTO
                    {
                        Id = e.Floor.Id,
                        Name = e.Floor.Name
                    } : null
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/Entertainment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EntertainmentDTO>> GetEntertainment(int id)
        {
            var item = await _context.Entertainment
                .Include(e => e.Category)
                .Include(e => e.Floor)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var dto = new EntertainmentDTO
            {
                Id = item.Id,
                Name = item.Name,
                ImageUrl = item.ImageUrl,
                Hours = $"{item.OpenTime} - {item.CloseTime}",
                Hotline = item.Hotline,
                Description = item.Description,
                CategoryId = item.CategoryId ?? 0,
                FloorId = item.FloorId ?? 0,
                Category = item.Category != null ? new CategoryDTO
                {
                    Id = item.Category.Id,
                    Name = item.Category.Name
                } : null,
                Floor = item.Floor != null ? new FloorDTO
                {
                    Id = item.Floor.Id,
                    Name = item.Floor.Name
                } : null
            };

            return Ok(dto);
        }
    }
}