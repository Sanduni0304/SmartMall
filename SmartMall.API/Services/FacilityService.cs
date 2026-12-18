using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services
{
    public class FacilityService
    {
        private readonly AppDbContext _context;

        public FacilityService(AppDbContext context)
        {
            _context = context;
        }

        // COMMON DTO MAPPING

        private IQueryable<FacilityDTO> GetFacilityQuery()
        {
            return _context.Facilities
                .AsNoTracking()
                .Select(f => new FacilityDTO
                {
                    Id = f.Id,
                    Name = f.Name,
                    LocationText = f.LocationText,
                    Description = f.Description,
                    IconUrl = f.IconUrl,
                    OpenTime = f.OpenTime,
                    CloseTime = f.CloseTime,
                    HotlineNumber = f.HotlineNumber,
                    FloorId = f.FloorId,
                    MapNodeId = f.MapNodeId,

                    MapX = f.MapNode != null
                        ? f.MapNode.X
                        : 0,

                    MapY = f.MapNode != null
                        ? f.MapNode.Y
                        : 0
                });
        }

        // GET ALL FACILITIES

        public async Task<List<FacilityDTO>> GetAllAsync()
        {
            return await GetFacilityQuery()
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        // GET FACILITY BY ID

        public async Task<FacilityDTO?> GetByIdAsync(int id)
        {
            return await GetFacilityQuery()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // VALIDATE FACILITY

        public async Task<string?> ValidateAsync(
            CreateFacilityDTO dto,
            int? excludeId = null)
        {
            // Validate Name

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Facility name is required.";
            }

            // Validate Floor

            if (!dto.FloorId.HasValue)
            {
                return "Please select a floor.";
            }

            var floorExists = await _context.Floors
                .AnyAsync(f => f.Id == dto.FloorId.Value);

            if (!floorExists)
            {
                return "Selected floor does not exist.";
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

                if (mapNode.FloorId != dto.FloorId.Value)
                {
                    return "The map node must belong to the selected floor.";
                }

                // Check duplicate facility at the same node

                var facilityName =
                    dto.Name.Trim().ToLowerInvariant();

                var duplicateExists =
                    await _context.Facilities.AnyAsync(f =>
                        f.Name.Trim().ToLower() == facilityName &&
                        f.FloorId == dto.FloorId &&
                        f.MapNodeId == dto.MapNodeId &&
                        (!excludeId.HasValue ||
                         f.Id != excludeId.Value));

                if (duplicateExists)
                {
                    return "This facility already exists at the selected map node.";
                }
            }

            // Validate Icon URL

            if (!string.IsNullOrWhiteSpace(dto.IconUrl))
            {
                // Allow an existing icon path to remain unchanged

                var existingIcon = excludeId.HasValue
                    ? await _context.Facilities
                        .Where(f => f.Id == excludeId.Value)
                        .Select(f => f.IconUrl)
                        .FirstOrDefaultAsync()
                    : null;

                if (dto.IconUrl.Trim() != existingIcon)
                {
                    if (!Uri.TryCreate(
                            dto.IconUrl.Trim(),
                            UriKind.Absolute,
                            out var iconUri) ||
                        (iconUri.Scheme != Uri.UriSchemeHttps &&
                         iconUri.Scheme != Uri.UriSchemeHttp))
                    {
                        return "Please provide a valid icon URL.";
                    }
                }
            }

            return null;
        }

        // CREATE FACILITY

        public async Task<FacilityDTO> CreateAsync(
            CreateFacilityDTO dto)
        {
            var facility = new Facility();

            await ApplyFacilityDataAsync(facility, dto);

            _context.Facilities.Add(facility);

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(facility.Id))!;
        }

        // UPDATE FACILITY

        public async Task<FacilityDTO?> UpdateAsync(
            int id,
            UpdateFacilityDTO dto)
        {
            var facility =
                await _context.Facilities.FindAsync(id);

            if (facility == null)
            {
                return null;
            }

            await ApplyFacilityDataAsync(facility, dto);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // COMMON CREATE / UPDATE MAPPING

        private async Task ApplyFacilityDataAsync(
            Facility facility,
            CreateFacilityDTO dto)
        {
            facility.Name = dto.Name.Trim();

            facility.IconUrl =
                dto.IconUrl?.Trim() ?? string.Empty;

            facility.FloorId = dto.FloorId;

            facility.MapNodeId = dto.MapNodeId;

            // Automatically generate LocationText
            // when creating or changing the floor

            var floor = await _context.Floors
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    f => f.Id == dto.FloorId);

            if (floor != null)
            {
                facility.LocationText = floor.Name;
            }
        }

        // DELETE FACILITY

        public async Task<bool> DeleteAsync(int id)
        {
            var facility =
                await _context.Facilities.FindAsync(id);

            if (facility == null)
            {
                return false;
            }

            _context.Facilities.Remove(facility);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}