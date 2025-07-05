using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ArchivedTripLocationCfg : IEntityTypeConfiguration<ArchivedTripLocationEntity>
    {
        public void Configure(EntityTypeBuilder<ArchivedTripLocationEntity> builder)
        {
            builder.ToTable("archived_trip_location");
            
            // Composite primary key
            builder.HasKey(tl => new { tl.TripId, tl.LocationId });

            // Properties
            builder.Property(tl => tl.Priority).IsRequired();

            // Relationships
            builder
                .HasOne(tl => tl.Trip)
                .WithMany(t => t.TripLocations)
                .HasForeignKey(tl => tl.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(tl => tl.Location)
                .WithMany()
                .HasForeignKey(tl => tl.LocationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index for location-based searches
            builder.HasIndex(tl => tl.LocationId);
        }
    }
}