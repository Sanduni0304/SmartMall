using Microsoft.EntityFrameworkCore;
using SmartMall.API.Models;

namespace SmartMall.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Floor> Floors { get; set; }
        public DbSet<Shop> Shops { get; set; }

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

        // Food & Dining
        public DbSet<DiningStore> DiningStores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Food & Dining: Configure one-to-one relationship
            // between an existing Shop and its DiningStore information.
            modelBuilder.Entity<DiningStore>()
                .HasOne(d => d.Shop)
                .WithOne()
                .HasForeignKey<DiningStore>(d => d.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            // Each Shop can have only one DiningStore record.
            modelBuilder.Entity<DiningStore>()
                .HasIndex(d => d.ShopId)
                .IsUnique();
        }

    }
}