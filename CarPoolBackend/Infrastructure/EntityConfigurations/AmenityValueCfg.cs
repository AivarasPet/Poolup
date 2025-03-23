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
        }
    }
}
