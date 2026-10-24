using Microsoft.EntityFrameworkCore;
using SmartMall.API.Models;

namespace SmartMall.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Floor> Floors { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<EntertainmentModel> Entertainment { get; set; }//add entertainment

        public DbSet<Category> Categories { get; set; }
        public DbSet<Facility> Facilities { get; set; }

        public DbSet<MapNode> MapNodes { get; set; }
        public DbSet<MapEdge> MapEdges { get; set; }
        public DbSet<Beacon> Beacons { get; set; }

        public DbSet<ParkingFloor> ParkingFloors { get; set; }
        public DbSet<ParkingZone> ParkingZones { get; set; }
        public DbSet<ParkingSlot> ParkingSlots { get; set; }

        public DbSet<ParkingRate> ParkingRates { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<ParkingSession> ParkingSessions { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<NavigationSession> NavigationSessions { get; set; }

        public DbSet<FoodDining> FoodDining { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Facility>().HasData(
                new Facility { Id = 1, Name = "Restrooms", LocationText = "Level 1, 2, 3", IconUrl = "restrooms_icon.png" },
                new Facility { Id = 2, Name = "Prayer Room", LocationText = "Level 2", IconUrl = "prayer_room_icon.png" },
                new Facility { Id = 3, Name = "Baby Care Room", LocationText = "Level 1", IconUrl = "baby_care_icon.png" },
                new Facility { Id = 4, Name = "ATM Machines", LocationText = "Level 1, 2", IconUrl = "atm_icon.png" },
                new Facility { Id = 5, Name = "Information Desk", LocationText = "Ground Floor", IconUrl = "info_desk_icon.png" },
                new Facility { Id = 6, Name = "First Aid", LocationText = "Level 1", IconUrl = "first_aid_icon.png" },
                new Facility { Id = 7, Name = "Wheelchair Access", LocationText = "All Levels", IconUrl = "wheelchair_icon.png" },
                new Facility { Id = 8, Name = "Elevators & Escalators", LocationText = "All Levels", IconUrl = "elevators_icon.png" }
            );
        }
    }
}