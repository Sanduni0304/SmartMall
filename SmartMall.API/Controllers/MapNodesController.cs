
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;

namespace SmartMall.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MapNodesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MapNodesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/MapNodes
        [HttpGet]
        public async Task<IActionResult> GetMapNodes()
        {
            var nodes = await _context.MapNodes
                .AsNoTracking()
                .Select(node => new
                {
                    node.Id,
                    node.Name,
                    node.X,
                    node.Y,
                    node.FloorId
                })
                .ToListAsync();

            return Ok(nodes);
        }
    }
}

