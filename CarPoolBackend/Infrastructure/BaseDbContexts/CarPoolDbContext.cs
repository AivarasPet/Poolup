using Carpool.Domain.DomainObjects;
using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.EntityConfigurations;
using Carpool.Infrastructure.Utils;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BaseDbContexts
{
    public class CarPoolDbContext : DbContext
    {
        public CarPoolDbContext(DbContextOptions<CarPoolDbContext> options)
            : base(options) { }

        public DbSet<TripEntity> Trip { get; set; }
        public DbSet<TripReservationEntity> TripReservation { get; set; }
        public DbSet<TripAmenityEntity> TripAmenity { get; set; }
        public DbSet<AmenityEntity> Amenity { get; set; }    
        public DbSet<AmenityValueEntity> AmenityValue { get; set; }    
        public DbSet<TripLocationEntity> TripLocation { get; set; }    
        public DbSet<UserEntity> User { get; set; }
        public DbSet<UserInfoEntity> UserInfo { get; set; }
        public DbSet<UserPhotoEntity> UserPhoto { get; set; }
        public DbSet<CarEntity> Car { get; set; }
        public DbSet<ConversationEntity> Conversation { get; set; }
        public DbSet<ConversationParticipantEntity> ConversationParticipant { get; set; }
        public DbSet<MessageEntity> Message { get; set; }
        public DbSet<UserReviewEntity> UserReview { get; set; }
        public DbSet<LocationPrediction> LocationPrediction { get; set; }
        public DbSet<LocationEntity> Location { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseSnakeCaseNamingConvention();

            // Apply entity configurations
            modelBuilder.ApplyConfiguration(new TripCfg());
            modelBuilder.ApplyConfiguration(new TripReservationCfg());
            modelBuilder.ApplyConfiguration(new TripLocationCfg());
            modelBuilder.ApplyConfiguration(new AmenityCfg());
            modelBuilder.ApplyConfiguration(new AmenityValueCfg());
            modelBuilder.ApplyConfiguration(new TripAmenityCfg());
            modelBuilder.ApplyConfiguration(new UserCfg());
            modelBuilder.ApplyConfiguration(new UserInfoCfg());
            modelBuilder.ApplyConfiguration(new UserPhotoCfg());
            modelBuilder.ApplyConfiguration(new CarCfg());
            modelBuilder.ApplyConfiguration(new ConversationCfg());
            modelBuilder.ApplyConfiguration(new ConversationParticipantCfg());
            modelBuilder.ApplyConfiguration(new MessageCfg());
            modelBuilder.ApplyConfiguration(new UserReviewCfg());
            modelBuilder.ApplyConfiguration(new LocationCfg());
        }
    }
}
