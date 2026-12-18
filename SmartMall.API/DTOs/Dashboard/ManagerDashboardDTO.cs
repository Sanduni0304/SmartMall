namespace SmartMall.API.DTOs.Dashboard
{
    public class ManagerDashboardDTO
    {
        public int TotalShops { get; set; }

        public int TotalFoodDining { get; set; }

        public int TotalCategories { get; set; }

        public int TotalEntertainment { get; set; }

        public int TotalFacilities { get; set; }

        public int ActivePromotions { get; set; }

        public List<FloorDistributionDTO> FloorDistribution { get; set; }
            = new List<FloorDistributionDTO>();
    }

    public class FloorDistributionDTO
    {
        public int FloorId { get; set; }

        public string FloorName { get; set; } = string.Empty;

        public int ShopCount { get; set; }

        public int FoodDiningCount { get; set; }

        public int EntertainmentCount { get; set; }

        public int FacilityCount { get; set; }
    }
}