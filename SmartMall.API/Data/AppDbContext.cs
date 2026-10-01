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
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<ParkingSession> ParkingSessions { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<NavigationSession> NavigationSessions { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Initial Floors
            modelBuilder.Entity<Floor>().HasData(
                new Floor { Id = 1, Level = 1 },
                new Floor { Id = 2, Level = 2 },
                new Floor { Id = 3, Level = 3 }
            );

            // 2. Initial Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Cinema" },
                new Category { Id = 2, Name = "Activities" },
                new Category { Id = 3, Name = "Kid Zone" },
                new Category { Id = 4, Name = "Events" }
            );

            // 3. Initial Entertainment
            modelBuilder.Entity<EntertainmentModel>().HasData(
                new EntertainmentModel { Id = 1, Name = "Movie Theaters", CategoryId = 1, FloorId = 3, Hours = "10 AM - 10 PM", Hotline = "0112345678", Description = "3D & IMAX Cinema" },
                new EntertainmentModel { Id = 2, Name = "Gaming Zone", CategoryId = 2, FloorId = 3, Hours = "09 AM - 11 PM", Hotline = "0112345679", Description = "Arcade & VR Games" },
                new EntertainmentModel { Id = 3, Name = "Kids Play Area", CategoryId = 3, FloorId = 2, Hours = "09 AM - 08 PM", Hotline = "0112345680", Description = "Fun zone for toddlers" }
            );
        }
    }
}