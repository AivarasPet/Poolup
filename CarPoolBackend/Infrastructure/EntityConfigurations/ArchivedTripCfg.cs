using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ArchivedTripCfg : IEntityTypeConfiguration<ArchivedTripEntity>
    {
        public void Configure(EntityTypeBuilder<ArchivedTripEntity> builder)
        {
            builder.ToTable("archived_trip");
            
            // Primary key
            builder.HasKey(t => t.Id);

            // Properties
            builder.Property(t => t.Description).HasMaxLength(500);
            builder.Property(t => t.CreationDate).IsRequired();
            builder.Property(t => t.DepartureDate).IsRequired();
            builder.Property(t => t.ArchivedDate).IsRequired();
            builder.Property(t => t.Price).IsRequired();
            builder.Property(t => t.TotalSeats).IsRequired();
            builder.Property(t => t.TakenSeats).IsRequired();
            builder.Property(t => t.Status).IsRequired();

            // Relationships
            builder
                .HasOne<UserEntity>(t => t.Driver)
                .WithMany()
                .HasForeignKey(t => t.DriverId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne<CarEntity>(t => t.Car)
                .WithMany()
                .HasForeignKey(t => t.CarId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Indexes for historical queries
            builder.HasIndex(t => t.DriverId);
            builder.HasIndex(t => t.DepartureDate);
            builder.HasIndex(t => t.ArchivedDate);
            builder.HasIndex(t => new { t.DriverId, t.DepartureDate }); // For user history queries
        }
    }
}