using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class TripAmenityCfg : IEntityTypeConfiguration<TripAmenityEntity>
    {
        public void Configure(EntityTypeBuilder<TripAmenityEntity> builder)
        {
            builder.HasKey(ta => new { ta.TripId, ta.AmenityId });

            builder
                .HasOne(ta => ta.Trip)
                .WithMany(t => t.TripAmenities)
                .HasForeignKey(ta => ta.TripId);

            builder
                .HasOne(ta => ta.Amenity)
                .WithMany()
                .HasForeignKey(ta => ta.AmenityId);
        }
    }

}
