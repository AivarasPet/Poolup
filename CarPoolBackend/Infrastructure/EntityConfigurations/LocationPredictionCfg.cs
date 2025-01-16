using Carpool.Domain.DomainObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class LocationPredictionCfg : IEntityTypeConfiguration<LocationPrediction>
    {
        public void Configure(EntityTypeBuilder<LocationPrediction> builder)
        {
            // Primary key
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Prediction).IsUnicode(true).HasMaxLength(1000);
            builder.Property(t => t.Key).IsUnicode(true).HasMaxLength(20);
            builder.Property(t => t.LastUpdate).HasPrecision(0);
        }
    }
}
