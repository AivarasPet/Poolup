using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BaseDbContexts
{
    public class CarPoolDbContext : DbContext
    {
        public CarPoolDbContext(DbContextOptions<CarPoolDbContext> options) : base(options) { }
        public DbSet<TripEntity> Trip { get; set; }
        public DbSet<UserEntity> User { get; set; }
        public DbSet<CarEntity> Car { get; set; }
    }
}
