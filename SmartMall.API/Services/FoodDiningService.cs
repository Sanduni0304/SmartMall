using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class FoodDiningService
    {
        private readonly AppDbContext _context;

        public FoodDiningService(AppDbContext context)
        {
            _context = context;
        }

        // COMMON DTO MAPPING

        private IQueryable<FoodDiningDTO> GetFoodDiningQuery()
        {
            return _context.FoodDining
                .AsNoTracking()
                .Select(f => new FoodDiningDTO
                {
                    Id = f.Id,

                    Name = f.Name,

                    Description = f.Description,

                    ImageUrl = f.ImageUrl,

                    UnitNumber = f.UnitNumber,

                    FloorId = f.FloorId,

                    CategoryId = f.CategoryId,

                    OpenTime = f.OpenTime,

                    CloseTime = f.CloseTime,

                    HotlineNumber = f.HotlineNumber,

                    CategoryName = f.Category != null
                        ? f.Category.Name
                        : "",

                    LocationText = f.Floor != null
                        ? f.Floor.Name + " - " + f.UnitNumber
                        : f.UnitNumber,

                    MapNodeId = f.MapNodeId,

                    MapX = f.MapNode != null
                        ? f.MapNode.X
                        : 0,

                    MapY = f.MapNode != null
                        ? f.MapNode.Y
                        : 0
                });
        }

        // GET ALL FOOD OUTLETS

        public async Task<List<FoodDiningDTO>> GetAllAsync()
        {
            return await GetFoodDiningQuery()
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        // GET FOOD OUTLET BY ID

        public async Task<FoodDiningDTO?> GetByIdAsync(int id)
        {
            return await GetFoodDiningQuery()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // VALIDATE FOOD OUTLET DATA

        public async Task<string?> ValidateAsync(
            CreateFoodDiningDTO dto,
            int? excludeId = null)
        {
            // Validate Name

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Food outlet name is required.";
            }

            // Validate Unit Number

            if (string.IsNullOrWhiteSpace(dto.UnitNumber))
            {
                return "Unit number is required.";
            }

            // Validate Floor

            var floorExists = await _context.Floors
                .AnyAsync(f => f.Id == dto.FloorId);

            if (!floorExists)
            {
                return "Selected floor does not exist.";
            }

            // Validate Category

            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    c => c.Id == dto.CategoryId);

            if (category == null)
            {
                return "Selected category does not exist.";
            }

            if (category.CategoryType != "Food")
            {
                return "Please select a Food category.";
            }

            // Validate Map Node

            if (dto.MapNodeId.HasValue)
            {
                var mapNode = await _context.MapNodes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        n => n.Id == dto.MapNodeId.Value);

                if (mapNode == null)
                {
                    return "Selected map node does not exist.";
                }

                if (mapNode.FloorId != dto.FloorId)
                {
                    return "The map node must belong to the selected floor.";
                }
            }

            // Validate Image URL

            if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                if (!Uri.TryCreate(
                        dto.ImageUrl.Trim(),
                        UriKind.Absolute,
                        out var imageUri) ||
                    (imageUri.Scheme != Uri.UriSchemeHttps &&
                     imageUri.Scheme != Uri.UriSchemeHttp))
                {
                    return "Please provide a valid image URL.";
                }
            }

            // Normalize Unit Number

            var unitNumber =
                dto.UnitNumber.Trim().ToLowerInvariant();

            // Check Duplicate Food Outlet Unit

            var unitExists = await _context.FoodDining
                .AnyAsync(f =>
                    f.FloorId == dto.FloorId &&
                    f.UnitNumber.Trim().ToLower() == unitNumber &&
                    (!excludeId.HasValue ||
                     f.Id != excludeId.Value));

            if (unitExists)
            {
                return "This unit number is already assigned to another food outlet on the selected floor.";
            }

            return null;
        }

        // CREATE FOOD OUTLET

        public async Task<FoodDiningDTO> CreateAsync(
            CreateFoodDiningDTO dto)
        {
            var foodOutlet = new FoodDining();

            ApplyFoodDiningData(foodOutlet, dto);

            _context.FoodDining.Add(foodOutlet);

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(foodOutlet.Id))!;
        }

        // UPDATE FOOD OUTLET

        public async Task<FoodDiningDTO?> UpdateAsync(
            int id,
            UpdateFoodDiningDTO dto)
        {
            var foodOutlet =
                await _context.FoodDining.FindAsync(id);

            if (foodOutlet == null)
            {
                return null;
            }

            ApplyFoodDiningData(foodOutlet, dto);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // COMMON CREATE / UPDATE MAPPING

        private static void ApplyFoodDiningData(
            FoodDining foodOutlet,
            CreateFoodDiningDTO dto)
        {
            foodOutlet.Name = dto.Name.Trim();

            foodOutlet.Description =
                dto.Description.Trim();

            foodOutlet.ImageUrl =
                dto.ImageUrl.Trim();

            foodOutlet.UnitNumber =
                dto.UnitNumber.Trim();

            foodOutlet.FloorId = dto.FloorId;

            foodOutlet.CategoryId = dto.CategoryId;

            foodOutlet.MapNodeId = dto.MapNodeId;

            foodOutlet.OpenTime =
                dto.OpenTime.Trim();

            foodOutlet.CloseTime =
                dto.CloseTime.Trim();

            foodOutlet.HotlineNumber =
                dto.HotlineNumber.Trim();
        }

        // CHECK RELATED PROMOTIONS

        public async Task<bool> HasPromotionsAsync(int id)
        {
            return await _context.Promotions
                .AnyAsync(p => p.FoodDiningId == id);
        }

        // DELETE FOOD OUTLET

        public async Task<bool> DeleteAsync(int id)
        {
            var foodOutlet =
                await _context.FoodDining.FindAsync(id);

            if (foodOutlet == null)
            {
                return false;
            }

            _context.FoodDining.Remove(foodOutlet);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
