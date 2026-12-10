using Microsoft.AspNetCore.Identity;
using SmartMall.API.Constants;
using SmartMall.API.Models;

namespace SmartMall.API.Data
{
    public static class AdminDbSeeder
    {
        // Create roles
        public static async Task SeedRolesAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                Roles.Owner,
                Roles.Manager,
                Roles.TechnicalOfficer
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role: {role}");
                    }
                }
            }
        }

        // Create initial Owner account
        public static async Task SeedOwnerAsync(
            IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var configuration = serviceProvider
                .GetRequiredService<IConfiguration>();

            var username = configuration["AdminSeed:Username"];
            var email = configuration["AdminSeed:Email"];
            var password = configuration["AdminSeed:Password"];
            var fullName = configuration["AdminSeed:FullName"];

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName))
            {
                throw new InvalidOperationException(
                    "Owner credentials are not configured.");
            }

            var existingOwner = await userManager
                .GetUsersInRoleAsync(Roles.Owner);

            if (existingOwner.Count > 0)
            {
                Console.WriteLine("Owner account already exists.");
                return;
            }

            var existingUser = await userManager
                .FindByNameAsync(username);

            var existingEmail = await userManager
                .FindByEmailAsync(email);

            if (existingUser != null || existingEmail != null)
            {
                throw new InvalidOperationException(
                    "Username or email already exists.");
            }

            var owner = new ApplicationUser
            {
                UserName = username,
                Email = email,
                FullName = fullName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager
                .CreateAsync(owner, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(errors);
            }

            var roleResult = await userManager
                .AddToRoleAsync(owner, Roles.Owner);

            if (!roleResult.Succeeded)
            {
                var cleanupResult = await userManager.DeleteAsync(owner);

                throw new InvalidOperationException(
                    cleanupResult.Succeeded
                        ? "Failed to assign Owner role."
                        : "Failed to assign role and clean up account.");
            }

            Console.WriteLine(
                "Owner account created successfully.");
        }
    }
}