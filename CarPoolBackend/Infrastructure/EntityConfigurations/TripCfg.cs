using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Carpool.Infrastructure.Entities;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class TripCfg : IEntityTypeConfiguration<TripEntity>
    {
        public void Configure(EntityTypeBuilder<TripEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);

                // Properties
                builder.Property(t => t.OriginCity)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(t => t.DestinationCity)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(t => t.OriginAddress)
                       .HasMaxLength(255);

                builder.Property(t => t.DestinationAddress)
                       .HasMaxLength(255);

                builder.Property(t => t.Description)
                       .HasMaxLength(500);

                // Relationships
                builder.HasOne<UserEntity>()
                       .WithMany()
                       .HasForeignKey(t => t.DriverId)
                       .IsRequired()
                       .OnDelete(DeleteBehavior.Restrict);  // Assuming you don't want to cascade delete users

                builder.HasOne<CarEntity>()
                       .WithMany()
                       .HasForeignKey(t => t.CarId)
                       .IsRequired(false)
                       .OnDelete(DeleteBehavior.SetNull);  // Set to null if the car is deleted
            }
        }
    }
}
