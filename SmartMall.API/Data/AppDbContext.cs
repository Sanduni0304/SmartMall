
using Microsoft.EntityFrameworkCore;
using SmartMall.API.Models;

namespace SmartMall.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Floor> Floors { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<EntertainmentModel> Entertainment { get; set; }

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

        public DbSet<ParkingRate> ParkingRates { get; set; }

        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<NavigationSession> NavigationSessions { get; set; }

        public DbSet<FoodDining> FoodDining { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Parking rates table
            modelBuilder.Entity<ParkingRate>(entity =>
            {
                entity.ToTable("parkingRates");

                entity.HasKey(p => p.id);

                entity.Property(p => p.id)
                    .ValueGeneratedOnAdd();

                entity.Property(p => p.VehicleType)
                    .IsRequired();

                entity.Property(p => p.RatePerHour)
                    .HasColumnType("numeric");
            });

            // Parking slot to parking zone relationship
            modelBuilder.Entity<ParkingSlot>()
                .HasOne<ParkingZone>()
                .WithMany()
                .HasForeignKey(p => p.ParkingZoneId);

            // Parking zone to parking floor relationship
            modelBuilder.Entity<ParkingZone>()
                .HasOne<ParkingFloor>()
                .WithMany()
                .HasForeignKey(p => p.ParkingFloorId);
        }
    }
}
