using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMall.API.DTOs
{
    public class EntertainmentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty; // Image path / URL එක සඳහා
        public string Hours { get; set; } = string.Empty;
        public string Hotline { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; // "General" වෙනුවට UI එකේ පෙන්වන Description එක
        public int CategoryId { get; set; }
        public int FloorId { get; set; }

        // Related Navigation / Joined Objects
        public CategoryDTO? Category { get; set; }
        public FloorDTO? Floor { get; set; }
    }
}
