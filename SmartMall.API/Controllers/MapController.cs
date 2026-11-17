using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.Models;
using Navigation = SmartMall.Navigation; 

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

        [HttpGet("route")]
        public async Task<IActionResult> GetRoute(
        [FromQuery] int startId,
        [FromQuery] int destNode)
        {
            if (startId <= 0 || destNode <= 0)
            {
                return BadRequest("Provide valid startId and destNode values.");
            }

            var mapNodes = await _context.MapNodes.ToListAsync();
            var nodesById = mapNodes.ToDictionary(node => node.Id);

            if (!nodesById.ContainsKey(startId) || !nodesById.ContainsKey(destNode))
            {
                return NotFound("Start or destination node not found.");
            }

            var mapEdges = await _context.MapEdges.ToListAsync();

            // Maps the API database model to the Shared Navigation model
            var engineNodes = mapNodes.Select(node => new Navigation.MapNode
            {
                Id = node.Id,
                X = node.X,
                Y = node.Y,
                FloorId = node.FloorId
            }).ToList();

            var engineEdges = new List<Navigation.MapEdge>();

            foreach (var edge in mapEdges)
            {
                if (!nodesById.TryGetValue(edge.StartNodeId, out var start) ||
                    !nodesById.TryGetValue(edge.EndNodeId, out var end))
                {
                    continue;
                }

                engineEdges.Add(new Navigation.MapEdge
                {
                    StartNodeId = start.Id,
                    EndNodeId = end.Id,
                    StartX = start.X,
                    StartY = start.Y,
                    EndX = end.X,
                    EndY = end.Y
                });
            }

            var engine = new Navigation.PathfindingEngine();
            var path = engine.FindShortestPath(engineNodes, engineEdges, startId, destNode);

            if (path.Count == 0)
            {
                return NotFound("No route found to this destination.");
            }

            return Ok(path.Select(node => new
            {
                id = node.Id,
                name = nodesById[node.Id].Name,
                x = node.X,
                y = node.Y,
                floorId = node.FloorId
            }));
        }
    }
}