using Microsoft.AspNetCore.Identity;
using SmartMall.API.DTOs.Auth;
using SmartMall.API.Models;
using SmartMall.API.Constants;

namespace SmartMall.API.Services
{
    public class AuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly TokenService _tokenService;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            TokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        // Login
        public async Task<LoginResponseDTO?> LoginAsync(
            LoginRequestDTO request)
        {
            // 1. Find user
            var user = await _userManager.FindByNameAsync(
                request.Username.Trim());

            if (user == null)
            {
                return null;
            }

            // 2. Check account status
            if (!user.IsActive)
            {
                return null;
            }

            // 3. Check account lockout
            if (await _userManager.IsLockedOutAsync(user))
            {
                return null;
            }

            // 4. Validate password
            var isPasswordValid =
                await _userManager.CheckPasswordAsync(
                    user,
                    request.Password);

            if (!isPasswordValid)
            {
                await _userManager.AccessFailedAsync(user);

                return null;
            }

            // 5. Reset failed login attempts
            var resetResult = await _userManager
                .ResetAccessFailedCountAsync(user);

            if (!resetResult.Succeeded)
            {
                return null;
            }

            // 6. Get user roles
            var roles = await _userManager
                .GetRolesAsync(user);

            // Each admin must have exactly one valid role
            if (roles.Count != 1)
            {
                return null;
            }

            var role = roles[0];

            if (role != Roles.Owner &&
                role != Roles.Manager &&
                role != Roles.TechnicalOfficer)
            {
                return null;
            }

            // 7. Generate JWT token
            var (token, expiresAt) =
                _tokenService.GenerateToken(user, roles);

            // 8. Return login response
            return new LoginResponseDTO
            {
                Token = token,

                ExpiresAt = expiresAt,

                User = new UserDTO
                {
                    Id = user.Id,

                    Username =
                        user.UserName ?? string.Empty,

                    FullName = user.FullName,

                    Email =
                        user.Email ?? string.Empty,

                    Role = role
                }
            };
        }

        // Get current authenticated user
        public async Task<UserDTO?> GetCurrentUserAsync(
            string userId)
        {
            // 1. Find user by ID
            var user = await _userManager
                .FindByIdAsync(userId);

            // 2. Check account status
            if (user == null || !user.IsActive)
            {
                return null;
            }

            // 3. Get user roles
            var roles = await _userManager
                .GetRolesAsync(user);

            // 4. Validate role
            if (roles.Count != 1)
            {
                return null;
            }

            var role = roles[0];

            if (role != Roles.Owner &&
                role != Roles.Manager &&
                role != Roles.TechnicalOfficer)
            {
                return null;
            }

            // 5. Return current user details
            return new UserDTO
            {
                Id = user.Id,

                Username =
                    user.UserName ?? string.Empty,

                FullName = user.FullName,

                Email =
                    user.Email ?? string.Empty,

                Role = role
            };
        }
    }
}