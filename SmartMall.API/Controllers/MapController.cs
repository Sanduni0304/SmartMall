using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MapController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Map/nodes
        [HttpGet("nodes")]
        public async Task<ActionResult<IEnumerable<MapNode>>> GetNodes()
        {
            return await _context.MapNodes.ToListAsync();
        }

        // GET: api/Map/edges
        [HttpGet("edges")]
        public async Task<ActionResult<IEnumerable<MapEdge>>> GetEdges()
        {
            return await _context.MapEdges.ToListAsync();
        }
    }
}