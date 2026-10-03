using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMall.API.Models
{
    public class EntertainmentModel
    {
        public int Id { get; set; }

        
        public string Name { get; set; } = string.Empty;
        
        

        public string Hours { get; set; } = string.Empty;
        public string Hotline { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        
        public int? FloorId { get; set; }
        public Floor? Floor { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        // Updated entertainment search logic
    }
}