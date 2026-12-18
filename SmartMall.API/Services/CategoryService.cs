using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL CATEGORIES
        public async Task<List<CategoryDTO>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryType)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    CategoryType = c.CategoryType
                })
                .ToListAsync();
        }

        // GET CATEGORY BY ID
        public async Task<CategoryDTO?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    CategoryType = c.CategoryType
                })
                .FirstOrDefaultAsync();
        }

        // CHECK DUPLICATE CATEGORY
        public async Task<bool> ExistsAsync(
            string name,
            string categoryType,
            int? excludeId = null)
        {
            var normalizedName = name.Trim().ToLower();
            var normalizedType = categoryType.Trim().ToLower();

            return await _context.Categories.AnyAsync(c =>
                c.Name.ToLower() == normalizedName &&
                c.CategoryType.ToLower() == normalizedType &&
                (!excludeId.HasValue || c.Id != excludeId.Value)
            );
        }

        // CREATE CATEGORY
        public async Task<CategoryDTO> CreateAsync(
            CreateCategoryDTO dto)
        {
            var category = new Category
            {
                Name = dto.Name.Trim(),
                CategoryType = dto.CategoryType.Trim()
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                CategoryType = category.CategoryType
            };
        }

        // UPDATE CATEGORY
        public async Task<CategoryDTO?> UpdateAsync(
            int id,
            UpdateCategoryDTO dto)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return null;
            }

            category.Name = dto.Name.Trim();
            category.CategoryType = dto.CategoryType.Trim();

            await _context.SaveChangesAsync();

            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                CategoryType = category.CategoryType
            };
        }

        // CHECK WHETHER CATEGORY IS IN USE
        public async Task<bool> IsInUseAsync(int id)
        {
            if (await _context.Shops
                .AnyAsync(s => s.CategoryId == id))
            {
                return true;
            }

            if (await _context.FoodDining
                .AnyAsync(f => f.CategoryId == id))
            {
                return true;
            }

            if (await _context.Entertainment
                .AnyAsync(e => e.CategoryId == id))
            {
                return true;
            }

            if (await _context.Promotions
                .AnyAsync(p => p.CategoryId == id))
            {
                return true;
            }

            return false;
        }

        // DELETE CATEGORY
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .FindAsync(id);

            if (category == null)
            {
                return false;
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}