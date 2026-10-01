using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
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
        public async Task<ActionResult<IEnumerable<EntertainmentModel>>> GetEntertainment()
        {
            return await _context.Entertainment.ToListAsync();
        }

        // GET: api/Entertainment/1
        [HttpGet("{id}")]
        public async Task<ActionResult<EntertainmentModel>> GetEntertainment(int id)
        {
            var entertainment =
                await _context.Entertainment.FindAsync(id);

            if (entertainment == null)
            {
                return NotFound();
            }

            return entertainment;
        }
    }
}
