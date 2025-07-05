using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ActiveTripAmenityCfg : IEntityTypeConfiguration<ActiveTripAmenityEntity>
    {
        public void Configure(EntityTypeBuilder<ActiveTripAmenityEntity> builder)
        {
            builder.ToTable("active_trip_amenity");
            
            // Composite primary key
            builder.HasKey(ta => new { ta.TripId, ta.AmenityValueId });

            // Relationships
            builder
                .HasOne(ta => ta.Trip)
                .WithMany(t => t.TripAmenities)
                .HasForeignKey(ta => ta.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(ta => ta.AmenityValue)
                .WithMany()
                .HasForeignKey(ta => ta.AmenityValueId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index for amenity-based searches
            builder.HasIndex(ta => ta.AmenityValueId);
        }
    }
}