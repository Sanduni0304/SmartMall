using Microsoft.EntityFrameworkCore;
using SmartMall.API.Data;
using SmartMall.API.DTOs;
using SmartMall.API.Models;

namespace SmartMall.API.Services;

public class SearchService
{
    private readonly AppDbContext _db;

    public SearchService(AppDbContext db)
    {
        _db = db;
    }

    // ------------------------------------------------------------
    // Main entry point: searches all categories (or just one)
    // category = null | "Shop" | "Food" | "Entertainment" | "Facility" | "Parking"
    // ------------------------------------------------------------
    public async Task<List<SearchResultDto>> SearchAsync(string query, string? category = null)
    {
        query = query.Trim();
        var pattern = $"%{EscapeLike(query)}%";

        // Small lookup tables, loaded once and reused by every category
        var floors = await _db.Floors
            .AsNoTracking()
            .ToDictionaryAsync(f => f.Id, f => f.Name);

        var categories = await _db.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.Name);

        // Category ids whose NAME matches the query (so "fashion" finds all fashion shops).
        // List<int?> works whether a model's CategoryId is int or int?
        var matchedCategoryIds = categories
            .Where(c => c.Value.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(c => (int?)c.Key)
            .ToList();

        var lookup = new Lookup(floors, categories);
        var results = new List<SearchResultDto>();

        // Run one after another (a DbContext can't run parallel queries)
        if (Wants(category, "Shop"))
            results.AddRange(await SearchShopsAsync(pattern, matchedCategoryIds, lookup));

        if (Wants(category, "Food"))
            results.AddRange(await SearchFoodAsync(pattern, matchedCategoryIds, lookup));

        if (Wants(category, "Entertainment"))
            results.AddRange(await SearchEntertainmentAsync(pattern, matchedCategoryIds, lookup));

        if (Wants(category, "Facility"))
            results.AddRange(await SearchFacilitiesAsync(pattern, lookup));

        if (Wants(category, "Parking"))
            results.AddRange(await SearchParkingAsync(query, pattern));

        // Names that START with the query come first, then alphabetical
        return results
            .OrderByDescending(r => r.Name.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            .ThenBy(r => r.Name)
            .Take(40)
            .ToList();
    }

    // ------------------------------------------------------------
    // Shops & Stores
    // ------------------------------------------------------------
    private async Task<List<SearchResultDto>> SearchShopsAsync(
        string pattern, List<int?> categoryIds, Lookup lookup)
    {
        var rows = await _db.Shops
            .AsNoTracking()
            .Where(s => EF.Functions.ILike(s.Name, pattern)
                     || EF.Functions.ILike(s.Description ?? "", pattern)
                     || EF.Functions.ILike(s.UnitNumber ?? "", pattern)
                     || categoryIds.Contains(s.CategoryId))
            .Take(20)
            .ToListAsync();

        return rows.Select(s => new SearchResultDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = "Shop",
            Detail = lookup.CategoryName(s.CategoryId),
            FloorName = lookup.FloorName(s.FloorId),
            UnitNumber = s.UnitNumber,
            ImageUrl = s.ImageUrl,
            MapNodeId = s.MapNodeId
        }).ToList();
    }

    // ------------------------------------------------------------
    // Food & Dining
    // ------------------------------------------------------------
    private async Task<List<SearchResultDto>> SearchFoodAsync(
        string pattern, List<int?> categoryIds, Lookup lookup)
    {
        var rows = await _db.FoodDining
            .AsNoTracking()
            .Where(f => EF.Functions.ILike(f.Name, pattern)
                     || EF.Functions.ILike(f.Description ?? "", pattern)
                     || EF.Functions.ILike(f.UnitNumber ?? "", pattern)
                     || categoryIds.Contains(f.CategoryId))
            .Take(20)
            .ToListAsync();

        return rows.Select(f => new SearchResultDto
        {
            Id = f.Id,
            Name = f.Name,
            Category = "Food",
            Detail = lookup.CategoryName(f.CategoryId),
            FloorName = lookup.FloorName(f.FloorId),
            UnitNumber = f.UnitNumber,
            ImageUrl = f.ImageUrl,
            MapNodeId = f.MapNodeId
        }).ToList();
    }

    // ------------------------------------------------------------
    // Entertainment & Events  (DbSet<EntertainmentModel> Entertainment)
    // ------------------------------------------------------------
    private async Task<List<SearchResultDto>> SearchEntertainmentAsync(
        string pattern, List<int?> categoryIds, Lookup lookup)
    {
        var rows = await _db.Entertainment
            .AsNoTracking()
            .Where(e => EF.Functions.ILike(e.Name, pattern)
                     || EF.Functions.ILike(e.Description ?? "", pattern)
                     || EF.Functions.ILike(e.UnitNumber ?? "", pattern)
                     || categoryIds.Contains(e.CategoryId))
            .Take(20)
            .ToListAsync();

        return rows.Select(e => new SearchResultDto
        {
            Id = e.Id,
            Name = e.Name,
            Category = "Entertainment",
            Detail = lookup.CategoryName(e.CategoryId),
            FloorName = lookup.FloorName(e.FloorId),
            UnitNumber = e.UnitNumber,
            ImageUrl = e.ImageUrl,
            MapNodeId = e.MapNodeId
        }).ToList();
    }

    // ------------------------------------------------------------
    // Facilities & Services
    // ------------------------------------------------------------
    private async Task<List<SearchResultDto>> SearchFacilitiesAsync(
        string pattern, Lookup lookup)
    {
        var rows = await _db.Facilities
            .AsNoTracking()
            .Where(f => EF.Functions.ILike(f.Name, pattern)
                     || EF.Functions.ILike(f.Description ?? "", pattern)
                     || EF.Functions.ILike(f.LocationText ?? "", pattern))
            .Take(20)
            .ToListAsync();

        return rows.Select(f => new SearchResultDto
        {
            Id = f.Id,
            Name = f.Name,
            Category = "Facility",
            Detail = f.LocationText,
            FloorName = lookup.FloorName(f.FloorId),
            ImageUrl = f.IconUrl,
            MapNodeId = f.MapNodeId
        }).ToList();
    }

    // ------------------------------------------------------------
    // Parking Information (info cards, not navigable)
    // ------------------------------------------------------------
    private async Task<List<SearchResultDto>> SearchParkingAsync(string query, string pattern)
    {
        var parkingWords = new[] { "park", "parking", "car", "vehicle", "bike", "slot", "rate", "price" };

        // Typing "parking", "car", "rate"... always shows parking info
        bool isParkingQuery = parkingWords.Any(w =>
            w.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            query.Contains(w, StringComparison.OrdinalIgnoreCase));

        var results = new List<SearchResultDto>();

        var floors = await _db.ParkingFloors
            .AsNoTracking()
            .Where(p => isParkingQuery
                     || EF.Functions.ILike(p.Name, pattern))
            .ToListAsync();

        results.AddRange(floors.Select(p => new SearchResultDto
        {
            Id = p.Id,
            Name = p.Name,
            Category = "Parking",
            Detail = "Parking floor"
        }));

        if (isParkingQuery)
        {
            var rates = await _db.ParkingRates
                .AsNoTracking()
                .ToListAsync();

            results.AddRange(rates.Select(r => new SearchResultDto
            {
                Id = (int)r.Id,
                Name = $"Parking rate - {r.VehicleType}",
                Category = "Parking",
                Detail = $"{r.RatePerHour:0.00} per hour"
            }));
        }

        return results;
    }

    // ------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------
    private static bool Wants(string? selected, string category) =>
        string.IsNullOrWhiteSpace(selected) ||
        string.Equals(selected, category, StringComparison.OrdinalIgnoreCase);

    // Stops users from typing % or _ and matching everything
    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\")
             .Replace("%", "\\%")
             .Replace("_", "\\_");

    private sealed class Lookup
    {
        private readonly Dictionary<int, string> _floors;
        private readonly Dictionary<int, string> _categories;

        public Lookup(Dictionary<int, string> floors, Dictionary<int, string> categories)
        {
            _floors = floors;
            _categories = categories;
        }

        public string? FloorName(int? floorId) =>
            floorId.HasValue && _floors.TryGetValue(floorId.Value, out var name) ? name : null;

        // Accepts int or int? so it works with any model
        public string? CategoryName(int? categoryId) =>
            categoryId.HasValue && _categories.TryGetValue(categoryId.Value, out var name) ? name : null;
    }
}