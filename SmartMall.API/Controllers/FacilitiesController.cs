using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.DTOs;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilitiesController : ControllerBase
    {
        private readonly FacilityService _facilityService;

        public FacilitiesController(
            FacilityService facilityService)
        {
            _facilityService = facilityService;
        }

        // GET: api/Facilities

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FacilityDTO>>>
            GetFacilities()
        {
            var facilities =
                await _facilityService.GetAllAsync();

            return Ok(facilities);
        }

        // GET: api/Facilities/5

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<FacilityDTO>>
            GetFacility(int id)
        {
            var facility =
                await _facilityService.GetByIdAsync(id);

            if (facility == null)
            {
                return NotFound(new
                {
                    message = "Facility not found."
                });
            }

            return Ok(facility);
        }

        // POST: api/Facilities

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<FacilityDTO>>
            CreateFacility(CreateFacilityDTO dto)
        {
            var validationError =
                await _facilityService.ValidateAsync(dto);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var facility =
                await _facilityService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetFacility),
                new { id = facility.Id },
                facility);
        }

        // PUT: api/Facilities/5

        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> UpdateFacility(
            int id,
            UpdateFacilityDTO dto)
        {
            var existingFacility =
                await _facilityService.GetByIdAsync(id);

            if (existingFacility == null)
            {
                return NotFound(new
                {
                    message = "Facility not found."
                });
            }

            var validationError =
                await _facilityService.ValidateAsync(dto, id);

            if (validationError != null)
            {
                return BadRequest(new
                {
                    message = validationError
                });
            }

            var updatedFacility =
                await _facilityService.UpdateAsync(id, dto);

            if (updatedFacility == null)
            {
                return NotFound(new
                {
                    message = "Facility not found."
                });
            }

            return NoContent();
        }

        // DELETE: api/Facilities/5

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> DeleteFacility(int id)
        {
            try
            {
                var deleted =
                    await _facilityService.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Facility not found."
                    });
                }

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message =
                        "Unable to delete this facility. Check related records."
                });
            }
        }
    }
}