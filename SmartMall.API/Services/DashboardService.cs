using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs.Dashboard;

namespace SmartMall.API.Services
{
    public class DashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ManagerDashboardDTO> GetManagerDashboardAsync()
        {
            var now = DateTime.UtcNow;

            // Total shops
            var totalShops =
                await _context.Shops.CountAsync();

            // Total food and dining outlets
            var totalFoodDining =
                await _context.FoodDining.CountAsync();

            // Total categories
            var totalCategories =
                await _context.Categories.CountAsync();

            // Total entertainment services
            var totalEntertainment =
                await _context.Entertainment.CountAsync();

            // Total facilities
            var totalFacilities =
                await _context.Facilities.CountAsync();

            // Currently active promotions
            var activePromotions =
                await _context.Promotions.CountAsync(p =>
                    p.IsActive &&
                    (p.ValidFrom == null || p.ValidFrom <= now) &&
                    (p.ValidUntil == null || p.ValidUntil >= now)
                );

            // Mall distribution by floor
            var floorDistribution =
                await _context.Floors
                    .AsNoTracking()
                    .OrderBy(f => f.Level)
                    .Select(f => new FloorDistributionDTO
                    {
                        FloorId = f.Id,

                        FloorName = f.Name,

                        ShopCount = _context.Shops.Count(
                            s => s.FloorId == f.Id
                        ),

                        FoodDiningCount = _context.FoodDining.Count(
                            fd => fd.FloorId == f.Id
                        ),

                        EntertainmentCount = _context.Entertainment.Count(
                            e => e.FloorId == f.Id
                        ),

                        FacilityCount = _context.Facilities.Count(
                            facility => facility.FloorId == f.Id
                        )
                    })
                    .ToListAsync();

            return new ManagerDashboardDTO
            {
                TotalShops = totalShops,

                TotalFoodDining = totalFoodDining,

                TotalCategories = totalCategories,

                TotalEntertainment = totalEntertainment,

                TotalFacilities = totalFacilities,

                ActivePromotions = activePromotions,

                FloorDistribution = floorDistribution
            };
        }
    }
}