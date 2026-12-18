using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class ShopService
    {
        private readonly AppDbContext _context;

        public ShopService(AppDbContext context)
        {
            _context = context;
        }

        // Common DTO Mapping
        private IQueryable<ShopDTO> GetShopQuery()
        {
            return _context.Shops
                .AsNoTracking()
                .Select(s => new ShopDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    ImageUrl = s.ImageUrl,
                    UnitNumber = s.UnitNumber,

                    FloorId = s.FloorId,
                    CategoryId = s.CategoryId,

                    OpenTime = s.OpenTime,
                    CloseTime = s.CloseTime,
                    HotlineNumber = s.HotlineNumber,

                    CategoryName = s.Category != null
                        ? s.Category.Name
                        : "Uncategorized",

                    LocationText =
                        $"Level {s.FloorId} - {s.UnitNumber}",

                    MapNodeId = s.MapNodeId,

                    MapX = s.MapNode != null
                        ? s.MapNode.X
                        : 0,

                    MapY = s.MapNode != null
                        ? s.MapNode.Y
                        : 0
                });
        }

        // GET ALL SHOPS
        public async Task<List<ShopDTO>> GetAllAsync()
        {
            return await GetShopQuery()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        // GET SHOP BY ID
        public async Task<ShopDTO?> GetByIdAsync(int id)
        {
            return await GetShopQuery()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // VALIDATE SHOP DATA
        public async Task<string?> ValidateAsync(
            CreateShopDTO dto,
            int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Shop name is required.";
            }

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

            if (category.CategoryType != "Shop")
            {
                return "Please select a Shop category.";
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

            // Check duplicate unit number on the same floor
            var unitNumber =
                dto.UnitNumber.Trim().ToLowerInvariant();

            var unitExists = await _context.Shops
                .AnyAsync(s =>
                    s.FloorId == dto.FloorId &&
                    s.UnitNumber.Trim().ToLower() == unitNumber &&
                    (!excludeId.HasValue ||
                     s.Id != excludeId.Value));

            if (unitExists)
            {
                return "This unit number is already assigned to another shop on the selected floor.";
            }

            return null;
        }

        // CREATE SHOP
        public async Task<ShopDTO> CreateAsync(
            CreateShopDTO dto)
        {
            var shop = new Shop();

            ApplyShopData(shop, dto);

            _context.Shops.Add(shop);

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(shop.Id))!;
        }

        // UPDATE SHOP
        public async Task<ShopDTO?> UpdateAsync(
            int id,
            UpdateShopDTO dto)
        {
            var shop = await _context.Shops.FindAsync(id);

            if (shop == null)
            {
                return null;
            }

            ApplyShopData(shop, dto);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // COMMON CREATE / UPDATE MAPPING
        private static void ApplyShopData(
            Shop shop,
            CreateShopDTO dto)
        {
            shop.Name = dto.Name.Trim();
            shop.Description = dto.Description.Trim();
            shop.ImageUrl = dto.ImageUrl.Trim();
            shop.UnitNumber = dto.UnitNumber.Trim();

            shop.FloorId = dto.FloorId;
            shop.CategoryId = dto.CategoryId;
            shop.MapNodeId = dto.MapNodeId;

            shop.OpenTime = dto.OpenTime.Trim();
            shop.CloseTime = dto.CloseTime.Trim();
            shop.HotlineNumber = dto.HotlineNumber.Trim();
        }

        // CHECK RELATED PROMOTIONS
        public async Task<bool> HasPromotionsAsync(int id)
        {
            return await _context.Promotions
                .AnyAsync(p => p.ShopId == id);
        }

        // DELETE SHOP
        public async Task<bool> DeleteAsync(int id)
        {
            var shop = await _context.Shops.FindAsync(id);

            if (shop == null)
            {
                return false;
            }

            _context.Shops.Remove(shop);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}