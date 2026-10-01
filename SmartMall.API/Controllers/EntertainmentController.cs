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
            var entertainments = await _context.Entertainment
                .Include(e => e.Category)
                .Include(e => e.Floor)
                .Select(e => new EntertainmentDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    Hours = e.Hours,
                    Hotline = e.Hotline,
                    Description = e.Description,
                    CategoryId = e.Id,
                    FloorId = e.Id,

                    Category = e.Category != null ? new CategoryDTO
                    {
                        Id = e.Category.Id,
                        Name = e.Category.Name,
                        CategoryType = e.Category.CategoryType
                    } : null,

                    Floor = e.Floor != null ? new FloorDTO
                    {
                        Id = e.Floor.Id,
                        Name = e.Floor.Name,
                        Level = e.Floor.Level
                    } : null
                })
                .ToListAsync();

            return Ok(entertainments);
        }

        // GET: api/Entertainment/1
        [HttpGet("{id}")]
        public async Task<ActionResult<EntertainmentDTO>> GetEntertainment(int id)
        {
            var entertainment = await _context.Entertainment
                .Include(e => e.Category)
                .Include(e => e.Floor)
                .Where(e => e.Id == id)
                .Select(e => new EntertainmentDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    Hours = e.Hours,
                    Hotline = e.Hotline,
                    Description = e.Description,
                    CategoryId = e.Id,
                    FloorId = e.Id,

                    Category = e.Category != null ? new CategoryDTO
                    {
                        Id = e.Category.Id,
                        Name = e.Category.Name,
                        CategoryType = e.Category.CategoryType
                    } : null,

                    Floor = e.Floor != null ? new FloorDTO
                    {
                        Id = e.Floor.Id,
                        Name = e.Floor.Name,
                        Level = e.Floor.Level
                    } : null
                })
                .FirstOrDefaultAsync();

            if (entertainment == null)
            {
                return NotFound();
            }

            return Ok(entertainment);
        }
    }
}