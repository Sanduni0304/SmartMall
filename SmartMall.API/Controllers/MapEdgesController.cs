
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;

namespace SmartMall.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MapEdgesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MapEdgesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/MapEdges
        [HttpGet]
        public async Task<IActionResult> GetMapEdges()
        {
            var edges = await _context.MapEdges
                .AsNoTracking()
                .Select(edge => new
                {
                    edge.Id,
                    edge.StartNodeId,
                    edge.EndNodeId,
                    edge.Distance
                })
                .ToListAsync();

            return Ok(edges);
        }
    }
}

