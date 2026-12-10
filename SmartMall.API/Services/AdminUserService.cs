using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Constants;
using SmartMall.API.DTOs.Admin;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class AdminUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminUserService(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // 1. Get all admin accounts
        public async Task<List<AdminUserDTO>> GetAllAsync()
        {
            var users = await _userManager.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            var result = new List<AdminUserDTO>();

            foreach (var user in users)
            {
                result.Add(await MapToDTOAsync(user));
            }

            return result;
        }

        // 2. Get admin by ID
        public async Task<AdminUserDTO?> GetByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return null;
            }

            return await MapToDTOAsync(user);
        }

        // 3. Create admin account
        public async Task<(AdminUserDTO? User, string? Error)>
            CreateAsync(CreateAdminDTO request)
        {
            // Only Manager and Technical Officer accounts
            if (request.Role != Roles.Manager &&
                request.Role != Roles.TechnicalOfficer)
            {
                return (null, "Invalid admin role.");
            }

            var username = request.Username.Trim();
            var email = request.Email.Trim();

            if (await _userManager.FindByNameAsync(username) != null)
            {
                return (null, "Username already exists.");
            }

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return (null, "Email already exists.");
            }

            var user = new ApplicationUser
            {
                FullName = request.FullName.Trim(),
                UserName = username,
                Email = email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(
                user,
                request.Password);

            if (!createResult.Succeeded)
            {
                return (null, string.Join(", ",
                    createResult.Errors.Select(e => e.Description)));
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user,
                request.Role);

            if (!roleResult.Succeeded)
            {
                var cleanupResult =
                    await _userManager.DeleteAsync(user);

                if (!cleanupResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Account creation cleanup failed.");
                }

                return (null, "Failed to assign admin role.");
            }

            return (await MapToDTOAsync(user), null);
        }

        // 4. Update admin details
        public async Task<(bool Success, string? Error)>
            UpdateAsync(string id, UpdateAdminDTO request)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return (false, "Admin account not found.");
            }

            if (await _userManager.IsInRoleAsync(user, Roles.Owner))
            {
                return (false, "Owner account cannot be modified here.");
            }

            var username = request.Username.Trim();
            var email = request.Email.Trim();

            var existingUsername =
                await _userManager.FindByNameAsync(username);

            if (existingUsername != null &&
                existingUsername.Id != id)
            {
                return (false, "Username already exists.");
            }

            var existingEmail =
                await _userManager.FindByEmailAsync(email);

            if (existingEmail != null &&
                existingEmail.Id != id)
            {
                return (false, "Email already exists.");
            }

            user.FullName = request.FullName.Trim();
            user.UserName = username;
            user.Email = email;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ",
                    result.Errors.Select(e => e.Description)));
            }

            return (true, null);
        }

        // 5. Activate or deactivate account
        public async Task<(bool Success, string? Error)>
            UpdateStatusAsync(string id, bool isActive)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return (false, "Admin account not found.");
            }

            if (await _userManager.IsInRoleAsync(user, Roles.Owner))
            {
                return (false, "Owner account status cannot be changed.");
            }

            user.IsActive = isActive;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ",
                    result.Errors.Select(e => e.Description)));
            }

            return (true, null);
        }

        // 6. Convert ApplicationUser to AdminUserDTO
        private async Task<AdminUserDTO> MapToDTOAsync(
            ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new AdminUserDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? string.Empty,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
