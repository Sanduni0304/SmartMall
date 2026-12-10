using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMall.API.DTOs.Auth;
using SmartMall.API.Services;
using SmartMall.API.Constants;
using System.Security.Claims;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // 1. Login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login(
            LoginRequestDTO request)
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            return Ok(result);
        }

        // 2. Get Current Authenticated User
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var userId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var user = await _authService
                .GetCurrentUserAsync(userId);

            if (user == null)
            {
                return Unauthorized();
            }

            return Ok(user);
        }

        // 3. Test JWT Authentication
        [Authorize]
        [HttpGet("test")]
        public IActionResult TestAuthentication()
        {
            return Ok(new
            {
                message = "Authentication successful.",
                username = User.Identity?.Name
            });
        }

        // 4. Test Owner Authorization
        [Authorize(Roles = Roles.Owner)]
        [HttpGet("owner-test")]
        public IActionResult TestOwner()
        {
            return Ok(new
            {
                message = "Owner access granted."
            });
        }

        // 5. Test Manager Authorization
        [Authorize(Roles = Roles.Manager)]
        [HttpGet("manager-test")]
        public IActionResult TestManager()
        {
            return Ok(new
            {
                message = "Manager access granted."
            });
        }

        // 6. Test Technical Officer Authorization
        [Authorize(Roles = Roles.TechnicalOfficer)]
        [HttpGet("technical-test")]
        public IActionResult TestTechnicalOfficer()
        {
            return Ok(new
            {
                message = "Technical Officer access granted."
            });
        }
    }
}