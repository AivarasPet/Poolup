using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class TripReservationCfg : IEntityTypeConfiguration<TripReservationEntity>
    {
        public void Configure(EntityTypeBuilder<TripReservationEntity> builder)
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

                builder.Property(t => t.UserOriginAddress)
                    .IsRequired()
                    .HasMaxLength(255);               
                
                builder.Property(t => t.UserDestinationAddress)
                    .IsRequired()
                    .HasMaxLength(255);

                builder.Property(t => t.WillDropOffUser)
                    .IsRequired(true).HasDefaultValue(false);

                builder.Property(t => t.WillPickUpUser)
                    .IsRequired(true).HasDefaultValue(false);
            }
        }
    }
}
