using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMall.API.Constants;
using SmartMall.API.DTOs.Admin;
using SmartMall.API.Services;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Owner)]
    public class AdminUsersController : ControllerBase
    {
        private readonly AdminUserService _adminUserService;

        public AdminUsersController(
            AdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        // GET: api/AdminUsers
        [HttpGet]
        public async Task<ActionResult<List<AdminUserDTO>>> GetAll()
        {
            var users = await _adminUserService.GetAllAsync();

            return Ok(users);
        }

        // GET: api/AdminUsers/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AdminUserDTO>> GetById(
            string id)
        {
            var user = await _adminUserService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    message = "Admin account not found."
                });
            }

            return Ok(user);
        }

        // POST: api/AdminUsers
        [HttpPost]
        public async Task<ActionResult<AdminUserDTO>> Create(
            CreateAdminDTO request)
        {
            var result =
                await _adminUserService.CreateAsync(request);

            if (result.User == null)
            {
                return BadRequest(new
                {
                    message = result.Error
                });
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.User.Id },
                result.User);
        }

        // PUT: api/AdminUsers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            string id,
            UpdateAdminDTO request)
        {
            if (await _adminUserService.GetByIdAsync(id) == null)
            {
                return NotFound(new
                {
                    message = "Admin account not found."
                });
            }

            var result = await _adminUserService.UpdateAsync(
                id,
                request);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Error
                });
            }

            return Ok(new
            {
                message = "Admin account updated successfully."
            });
        }

        // PATCH: api/AdminUsers/{id}/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            string id,
            UpdateAdminStatusDTO request)
        {
            if (await _adminUserService.GetByIdAsync(id) == null)
            {
                return NotFound(new
                {
                    message = "Admin account not found."
                });
            }

            if (!request.IsActive.HasValue)
            {
                return BadRequest(new
                {
                    message = "Account status is required."
                });
            }

            var result =
                await _adminUserService.UpdateStatusAsync(
                    id,
                    request.IsActive.Value);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    message = result.Error
                });
            }

            return Ok(new
            {
                message = request.IsActive.Value
                    ? "Admin account activated successfully."
                    : "Admin account deactivated successfully."
            });
        }
    }
}
