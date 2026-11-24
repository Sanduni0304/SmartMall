using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMall.Kiosk.Models
{
    public class SearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;   // Shop | Food | Entertainment | Facility | Parking
        public string? Detail { get; set; }
        public string? FloorName { get; set; }
        public string? UnitNumber { get; set; }
        public string? ImageUrl { get; set; }
        public int? MapNodeId { get; set; }
        public bool IsNavigable => MapNodeId.HasValue;

        // Used by the results list
        public string SubText
        {
            get
            {
                var parts = new List<string> { Category };
                if (!string.IsNullOrWhiteSpace(FloorName)) parts.Add(FloorName!);
                if (!string.IsNullOrWhiteSpace(UnitNumber)) parts.Add("Unit " + UnitNumber);
                return string.Join("  •  ", parts);
            }
        }
    }
}
