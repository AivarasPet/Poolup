using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class AmenityCfg : IEntityTypeConfiguration<AmenityEntity>
    {
        public void Configure(EntityTypeBuilder<AmenityEntity> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();
            builder.Property(a => a.Name).HasMaxLength(100).IsUnicode(false).IsRequired();
        }
    }
}
