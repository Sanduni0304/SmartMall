using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Models;

namespace SmartMall.API.Data
{
    public class AdminDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public AdminDbContext(
            DbContextOptions<AdminDbContext> options)
            : base(options)
        {
        }
    }
}