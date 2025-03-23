using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class TripLocationCfg : IEntityTypeConfiguration<TripLocationEntity>
    {
        public void Configure(EntityTypeBuilder<TripLocationEntity> builder)
        {
            builder.HasKey(tl => new { tl.TripId, tl.LocationId });

            builder
                .HasOne(tl => tl.Trip)
                .WithMany(t => t.TripLocations)
                .HasForeignKey(tl => tl.TripId);

            builder
                .HasOne(tl => tl.Location)
                .WithMany()
                .HasForeignKey(tl => tl.LocationId);
        }
    }
}
