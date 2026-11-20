using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilitiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FacilitiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Facilities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacilityDTO>>> GetFacilities()
        {
            var facilities = await _context.Facilities
                .Include(f => f.Floor)
                .Include(f => f.MapNode)   // 1. INCLUDE MAPNODES
                .Select(f => new FacilityDTO
                {
                    Id = f.Id,
                    Name = f.Name,
                    LocationText = f.LocationText,
                    Description = f.Description,
                    IconUrl = f.IconUrl,
                    OpenTime = f.OpenTime,
                    CloseTime = f.CloseTime,
                    HotlineNumber = f.HotlineNumber,
                    FloorId = f.FloorId,

                    // 2. MAP COORDINATES FROM MAPNODE
                    MapNodeId = f.MapNodeId,
                    MapX = f.MapNode != null ? f.MapNode.X : 0,
                    MapY = f.MapNode != null ? f.MapNode.Y : 0
                })
                .ToListAsync();

            return Ok(facilities);
        }

        // GET: api/Facilities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacilityDTO>> GetFacility(int id)
        {
            var facility = await _context.Facilities
                .Include(f => f.Floor)
                .Include(f => f.MapNode)   // 1. INCLUDE MAPNODES
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facility == null) return NotFound();

            return Ok(new FacilityDTO
            {
                Id = facility.Id,
                Name = facility.Name,
                LocationText = facility.LocationText,
                Description = facility.Description,
                IconUrl = facility.IconUrl,
                OpenTime = facility.OpenTime,
                CloseTime = facility.CloseTime,
                HotlineNumber = facility.HotlineNumber,
                FloorId = facility.FloorId,

                // 2. MAP COORDINATES FROM MAPNODE
                MapNodeId = facility.MapNodeId,
                MapX = facility.MapNode != null ? facility.MapNode.X : 0,
                MapY = facility.MapNode != null ? facility.MapNode.Y : 0
            });
        }

        // POST: api/Facilities
        [HttpPost]
        public async Task<ActionResult<FacilityDTO>> CreateFacility(FacilityDTO facilityDto)
        {
            var facility = new Facility
            {
                Name = facilityDto.Name,
                LocationText = facilityDto.LocationText,
                Description = facilityDto.Description,
                IconUrl = facilityDto.IconUrl,
                OpenTime = facilityDto.OpenTime,
                CloseTime = facilityDto.CloseTime,
                HotlineNumber = facilityDto.HotlineNumber,
                FloorId = facilityDto.FloorId,
                MapNodeId = facilityDto.MapNodeId   // ADDED MAPNODEID
            };

            _context.Facilities.Add(facility);
            await _context.SaveChangesAsync();

            facilityDto.Id = facility.Id;

            return CreatedAtAction(nameof(GetFacility), new { id = facility.Id }, facilityDto);
        }

        // PUT: api/Facilities/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFacility(int id, FacilityDTO facilityDto)
        {
            if (id != facilityDto.Id) return BadRequest();

            var facility = await _context.Facilities.FindAsync(id);
            if (facility == null) return NotFound();

            facility.Name = facilityDto.Name;
            facility.LocationText = facilityDto.LocationText;
            facility.Description = facilityDto.Description;
            facility.IconUrl = facilityDto.IconUrl;
            facility.OpenTime = facilityDto.OpenTime;
            facility.CloseTime = facilityDto.CloseTime;
            facility.HotlineNumber = facilityDto.HotlineNumber;
            facility.FloorId = facilityDto.FloorId;
            facility.MapNodeId = facilityDto.MapNodeId;   // ADDED MAPNODEID

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Facilities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacility(int id)
        {
            var facility = await _context.Facilities.FindAsync(id);
            if (facility == null) return NotFound();

            _context.Facilities.Remove(facility);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}