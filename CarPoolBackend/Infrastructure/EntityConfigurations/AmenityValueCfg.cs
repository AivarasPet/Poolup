using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class AmenityValueCfg : IEntityTypeConfiguration<AmenityValueEntity>
    {
        public void Configure(EntityTypeBuilder<AmenityValueEntity> builder)
        {
            builder.HasKey(av => av.Id);

            builder
                .HasOne(av => av.Amenity)
                .WithMany(a => a.Values)
                .HasForeignKey(av => av.AmenityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(av => av.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            builder.Property(av => av.Value)
                .IsRequired();

            // Index on AmenityId for faster lookups by amenity
            builder.HasIndex(av => av.AmenityId)
                .HasDatabaseName("idx_amenity_value_amenity_id");

            // Unique constraint to prevent duplicate values for same amenity
            builder.HasIndex(av => new { av.AmenityId, av.Value })
                .IsUnique()
                .HasDatabaseName("idx_amenity_value_unique");
        }
    }
}
