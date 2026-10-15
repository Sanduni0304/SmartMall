using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.Models;

namespace SmartMall.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PromotionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Promotions
        // Retrieve active promotions with their category and business details.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotions(
            [FromQuery] string? categoryType)
        {
            var query = _context.Promotions
                .Include(p => p.Category)
                .Include(p => p.Shop)
                .Include(p => p.FoodDining)
                .Include(p => p.Entertainment)
                .Where(p => p.IsActive);

            // Filter by the existing category type: Shop, Food, or Entertainment.
            if (!string.IsNullOrWhiteSpace(categoryType) &&
                !categoryType.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p =>
                    p.Category != null &&
                    p.Category.CategoryType.ToLower() ==
                    categoryType.ToLower());
            }

            return await query.ToListAsync();
        }

        // POST: api/Promotions
        // Create a promotion.
        [HttpPost]
        public async Task<ActionResult> CreatePromotion(Promotion promotion)
        {
            _context.Promotions.Add(promotion);
            await _context.SaveChangesAsync();

            return Ok(promotion);
        }
    }
}
