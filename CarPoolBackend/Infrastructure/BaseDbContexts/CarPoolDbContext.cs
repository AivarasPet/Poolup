using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BaseDbContexts
{
    public class CarPoolDbContext : DbContext
    {
        public CarPoolDbContext(DbContextOptions<CarPoolDbContext> options) : base(options) { }
        public DbSet<InquiryEntity> InquiryEntities { get; set; }
        public DbSet<UserEntity> UserEntities { get; set; }
    }
}
