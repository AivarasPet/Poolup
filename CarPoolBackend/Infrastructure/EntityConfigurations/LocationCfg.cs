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

            // Index on FriendlyName
            builder.HasIndex(c => c.FriendlyName);
        }
    }
}
