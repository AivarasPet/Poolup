using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class LocationCfg : IEntityTypeConfiguration<LocationEntity>
    {
        public void Configure(EntityTypeBuilder<LocationEntity> builder)
        {
            // Primary key
            builder.HasKey(t => t.Id);

            // Required properties with string length limitations
            builder.Property(c => c.FriendlyName).IsRequired().HasMaxLength(50).IsUnicode(false);

            builder.Property(c => c.Name).IsRequired().HasMaxLength(50).IsUnicode(true);

            // Coordinate properties
            builder.Property(c => c.Latitude).IsRequired().HasPrecision(18, 6);
            builder.Property(c => c.Longitude).IsRequired().HasPrecision(18, 6);

            // Index on FriendlyName
            builder.HasIndex(c => c.FriendlyName);
            
            // Case-insensitive index on Name for Lithuanian character searches
            builder.HasIndex(c => c.Name)
                .HasDatabaseName("idx_location_name_ci");
        }
    }
}
