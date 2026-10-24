using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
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
        public async Task<ActionResult<IEnumerable<Facility>>> GetFacilities()
        {
            return await _context.Facilities
                .AsNoTracking()
                .ToListAsync();
        }

        // GET: api/Facilities/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Facility>> GetFacility(int id)
        {
            var facility = await _context.Facilities.FindAsync(id);

            if (facility == null)
                return NotFound(new { message = "Facility not found." });

            return Ok(facility);
        }

        // POST: api/Facilities
        [HttpPost]
        public async Task<ActionResult<Facility>> CreateFacility(Facility facility)
        {
            facility.Id = 0;

            _context.Facilities.Add(facility);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetFacility),
                new { id = facility.Id },
                facility);
        }

        // PUT: api/Facilities/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFacility(
            int id, Facility facility)
        {
            if (id != facility.Id)
                return BadRequest(new { message = "ID mismatch." });

            var existingFacility = await _context.Facilities.FindAsync(id);

            if (existingFacility == null)
                return NotFound(new { message = "Facility not found." });

            _context.Entry(existingFacility).CurrentValues.SetValues(facility);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Facilities/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacility(int id)
        {
            var facility = await _context.Facilities.FindAsync(id);

            if (facility == null)
                return NotFound(new { message = "Facility not found." });

            _context.Facilities.Remove(facility);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}