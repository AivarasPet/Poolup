using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Carpool.Domain.Enum;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ArchivedTripAmenityCfg : IEntityTypeConfiguration<ArchivedTripAmenityEntity>
    {
        public void Configure(EntityTypeBuilder<ArchivedTripAmenityEntity> builder)
        {
            builder.ToTable("archived_trip_amenity");
            
            // Composite primary key
            builder.HasKey(ta => new { ta.TripId, ta.Amenity });

            // Enum configuration for PostgreSQL
            builder
                .Property(ta => ta.Amenity)
                .HasConversion<byte>()
                .HasColumnName("amenity");

            // Relationships
            builder
                .HasOne(ta => ta.Trip)
                .WithMany(t => t.TripAmenities)
                .HasForeignKey(ta => ta.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index for amenity-based searches
            builder.HasIndex(ta => ta.Amenity);
        }
    }
}