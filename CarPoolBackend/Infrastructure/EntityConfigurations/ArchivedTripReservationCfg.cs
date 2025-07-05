using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ArchivedTripReservationCfg : IEntityTypeConfiguration<ArchivedTripReservationEntity>
    {
        public void Configure(EntityTypeBuilder<ArchivedTripReservationEntity> builder)
        {
            builder.ToTable("archived_trip_reservation");
            
            // Primary key
            builder.HasKey(tr => tr.Id);

            // Properties
            builder.Property(tr => tr.Seats).IsRequired();
            builder.Property(tr => tr.ReservationDate).IsRequired();
            builder.Property(tr => tr.Status).IsRequired();
            builder.Property(tr => tr.MessageId).IsRequired();

            // Relationships
            builder
                .HasOne(tr => tr.Trip)
                .WithMany(t => t.Reservations)
                .HasForeignKey(tr => tr.TripId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(tr => tr.User)
                .WithMany()
                .HasForeignKey(tr => tr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(tr => tr.TripId);
            builder.HasIndex(tr => tr.UserId);
            builder.HasIndex(tr => new { tr.TripId, tr.UserId });
        }
    }
}