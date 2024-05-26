using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.EntityConfigurations;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BaseDbContexts
{
    public class CarPoolDbContext : DbContext
    {
        public CarPoolDbContext(DbContextOptions<CarPoolDbContext> options) : base(options)
        {
        }

        public DbSet<TripEntity> Trip { get; set; }
        public DbSet<TripReservationEntity> TripReservation { get; set; }
        public DbSet<UserEntity> User { get; set; }
        public DbSet<CarEntity> Car { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply entity configurations
            modelBuilder.ApplyConfiguration(new TripCfg());
            modelBuilder.ApplyConfiguration(new TripReservationCfg());
            modelBuilder.ApplyConfiguration(new UserCfg());
            modelBuilder.ApplyConfiguration(new CarCfg());
        }
    }
}
