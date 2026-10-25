
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ParkingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Parking/zones
        [HttpGet("zones")]
        public async Task<IActionResult> GetZones()
        {
            var zones = await _context.ParkingZones.ToListAsync();
            return Ok(zones);
        }

        // GET: api/Parking/slots
        [HttpGet("slots")]
        public async Task<IActionResult> GetSlots()
        {
            var slots = await _context.ParkingSlots.ToListAsync();
            return Ok(slots);
        }

        // GET: api/Parking/floors
        [HttpGet("floors")]
        public async Task<IActionResult> GetFloors()
        {
            var floors = await _context.ParkingFloors.ToListAsync();
            return Ok(floors);
        }

        // GET: api/Parking/rates
        [HttpGet("rates")]
        public async Task<IActionResult> GetRates()
        {
            var rates = await _context.ParkingRates.ToListAsync();
            return Ok(rates);
        }

        // GET: api/Parking/find-car/ABC-1234
        [HttpGet("find-car/{licensePlate}")]
        public async Task<IActionResult> FindCar(string licensePlate)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                return BadRequest(new
                {
                    message = "Please provide a vehicle number plate."
                });
            }

            string plate = licensePlate.Trim();

            // 1. Find vehicle by number plate
            var vehicle = await _context.Vehicles
                .FirstOrDefaultAsync(v =>
                    v.LicensePlate.ToLower() == plate.ToLower());

            if (vehicle == null)
            {
                return NotFound(new
                {
                    message = "Vehicle number plate not found."
                });
            }

            // 2. Find the latest parking session
            var session = await _context.ParkingSessions
                .Where(s => s.VehicleId == vehicle.Id)
                .OrderByDescending(s => s.EntryTime)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                return NotFound(new
                {
                    message = "No parking session found for this vehicle."
                });
            }

            // 3. Find parking slot
            var slot = await _context.ParkingSlots
                .FirstOrDefaultAsync(s =>
                    s.Id == session.ParkingSlotId);

            if (slot == null)
            {
                return NotFound(new
                {
                    message = "Parking slot for this session was not found."
                });
            }

            // 4. Find parking zone
            var zone = await _context.ParkingZones
                .FirstOrDefaultAsync(z =>
                    z.Id == slot.ParkingZoneId);

            // 5. Return vehicle parking details
            return Ok(new
            {
                vehicleId = vehicle.Id,
                licensePlate = vehicle.LicensePlate,
                parkingSessionId = session.Id,
                zoneName = zone?.Name ?? "Unknown",
                slotNumber = slot.SlotNumber,
                entryTime = session.EntryTime,
                isOccupied = slot.IsOccupied
            });
        }
    }
}
