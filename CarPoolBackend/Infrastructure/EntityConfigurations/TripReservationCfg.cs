using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class TripReservationCfg : IEntityTypeConfiguration<TripReservationEntity>
    {
        public void Configure(EntityTypeBuilder<TripReservationEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);
            }
        }
    }
}
