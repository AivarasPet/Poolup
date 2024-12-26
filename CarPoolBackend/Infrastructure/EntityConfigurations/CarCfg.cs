using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class CarCfg : IEntityTypeConfiguration<CarEntity>
    {
        public void Configure(EntityTypeBuilder<CarEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);

                builder
                    .Property(c => c.LicenseNumber)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);

                // Required properties with string length limitations
                builder.Property(c => c.Maker).IsRequired().HasMaxLength(100);

                builder.Property(c => c.Model).HasMaxLength(100);

                // Year property, no special configuration needed beyond defining it as non-nullable
                builder.Property(c => c.Year).IsRequired();

                builder.Property(c => c.IsDeleted).IsRequired().HasDefaultValue(false);

                // UserId as a foreign key to a UserEntity
                builder
                    .HasOne<UserEntity>()
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
}
