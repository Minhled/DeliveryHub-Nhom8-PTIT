using Microsoft.EntityFrameworkCore;
using ShipmentService.Models;

namespace ShipmentService.Data;

public class ShipmentDbContext : DbContext
{
    public ShipmentDbContext(DbContextOptions<ShipmentDbContext> options) : base(options) { }
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<TrackingEvent> TrackingEvents => Set<TrackingEvent>();
    public DbSet<DeliveryProof> DeliveryProofs => Set<DeliveryProof>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(x => x.TrackingCode);
            entity.Property(x => x.TrackingCode).HasMaxLength(40);
            entity.Property(x => x.SenderName).HasMaxLength(150);
            entity.Property(x => x.SenderPhone).HasMaxLength(30);
            entity.Property(x => x.RecipientName).HasMaxLength(150);
            entity.Property(x => x.RecipientPhone).HasMaxLength(30);
            entity.Property(x => x.PickupAddress).HasMaxLength(500);
            entity.Property(x => x.DeliveryAddress).HasMaxLength(500);
            entity.Property(x => x.ShippingFee).HasPrecision(18, 2);
            entity.Property(x => x.DistanceKm).HasPrecision(10, 2);
            entity.Property(x => x.WeightKg).HasPrecision(10, 2);
            entity.Property(x => x.Currency).HasMaxLength(8);
            entity.Property(x => x.Status).HasMaxLength(30);
        });
    }
}