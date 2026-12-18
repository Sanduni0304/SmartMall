using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class EntertainmentService
    {
        private readonly AppDbContext _context;

        public EntertainmentService(AppDbContext context)
        {
            _context = context;
        }

        // COMMON DTO MAPPING

        private IQueryable<EntertainmentDTO>
            GetEntertainmentQuery()
        {
            return _context.Entertainment
                .AsNoTracking()
                .Select(e => new EntertainmentDTO
                {
                    Id = e.Id,

                    Name = e.Name,

                    Description = e.Description,

                    ImageUrl = e.ImageUrl,

                    UnitNumber =
                        e.UnitNumber ?? string.Empty,

                    OpenTime = e.OpenTime,

                    CloseTime = e.CloseTime,

                    Hotline = e.Hotline,

                    FloorId = e.FloorId ?? 0,

                    CategoryId = e.CategoryId ?? 0,

                    CategoryName = e.Category != null
                        ? e.Category.Name
                        : "Uncategorized",

                    LocationText = e.Floor != null
                        ? e.Floor.Name + " - " +
                          (e.UnitNumber ?? string.Empty)
                        : (e.UnitNumber ?? string.Empty),

                    MapNodeId = e.MapNodeId,

                    MapX = e.MapNode != null
                        ? e.MapNode.X
                        : 0,

                    MapY = e.MapNode != null
                        ? e.MapNode.Y
                        : 0
                });
        }

        // GET ALL ENTERTAINMENT VENUES

        public async Task<List<EntertainmentDTO>>
            GetAllAsync()
        {
            return await GetEntertainmentQuery()
                .OrderBy(e => e.Name)
                .ToListAsync();
        }

        // GET ENTERTAINMENT BY ID

        public async Task<EntertainmentDTO?>
            GetByIdAsync(int id)
        {
            return await GetEntertainmentQuery()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        // VALIDATE ENTERTAINMENT DATA

        public async Task<string?> ValidateAsync(
            CreateEntertainmentDTO dto,
            int? excludeId = null)
        {
            // Validate Name

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Entertainment name is required.";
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

            if (category.CategoryType != "Entertainment")
            {
                return "Please select an Entertainment category.";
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

            // Check Duplicate Unit Number

            var unitExists = await _context.Entertainment
                .AnyAsync(e =>
                    e.FloorId == dto.FloorId &&
                    e.UnitNumber != null &&
                    e.UnitNumber.Trim().ToLower() == unitNumber &&
                    (!excludeId.HasValue ||
                     e.Id != excludeId.Value));

            if (unitExists)
            {
                return "This unit number is already assigned to another entertainment venue on the selected floor.";
            }

            return null;
        }

        // CREATE ENTERTAINMENT

        public async Task<EntertainmentDTO> CreateAsync(
            CreateEntertainmentDTO dto)
        {
            var entertainment = new EntertainmentModel();

            ApplyEntertainmentData(entertainment, dto);

            _context.Entertainment.Add(entertainment);

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(entertainment.Id))!;
        }

        // UPDATE ENTERTAINMENT

        public async Task<EntertainmentDTO?> UpdateAsync(
            int id,
            UpdateEntertainmentDTO dto)
        {
            var entertainment =
                await _context.Entertainment.FindAsync(id);

            if (entertainment == null)
            {
                return null;
            }

            ApplyEntertainmentData(entertainment, dto);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // COMMON CREATE / UPDATE MAPPING

        private static void ApplyEntertainmentData(
            EntertainmentModel entertainment,
            CreateEntertainmentDTO dto)
        {
            entertainment.Name = dto.Name.Trim();

            entertainment.Description =
                dto.Description.Trim();

            entertainment.ImageUrl =
                string.IsNullOrWhiteSpace(dto.ImageUrl)
                    ? null
                    : dto.ImageUrl.Trim();

            entertainment.UnitNumber =
                dto.UnitNumber.Trim();

            entertainment.FloorId = dto.FloorId;

            entertainment.CategoryId = dto.CategoryId;

            entertainment.MapNodeId = dto.MapNodeId;

            entertainment.OpenTime =
                string.IsNullOrWhiteSpace(dto.OpenTime)
                    ? null
                    : dto.OpenTime.Trim();

            entertainment.CloseTime =
                string.IsNullOrWhiteSpace(dto.CloseTime)
                    ? null
                    : dto.CloseTime.Trim();

            entertainment.Hotline =
                dto.Hotline.Trim();
        }

        // CHECK RELATED PROMOTIONS

        public async Task<bool> HasPromotionsAsync(int id)
        {
            return await _context.Promotions
                .AnyAsync(p => p.EntertainmentId == id);
        }

        // DELETE ENTERTAINMENT

        public async Task<bool> DeleteAsync(int id)
        {
            var entertainment =
                await _context.Entertainment.FindAsync(id);

            if (entertainment == null)
            {
                return false;
            }

            _context.Entertainment.Remove(entertainment);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}