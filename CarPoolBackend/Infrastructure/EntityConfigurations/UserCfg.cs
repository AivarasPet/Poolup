using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class UserCfg : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);

                // Required properties with string length limitations
                builder.Property(c => c.Username).IsRequired().HasMaxLength(100);

                builder.Property(c => c.Password).IsRequired().HasMaxLength(100);

                builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20).IsUnicode(false);
            }
        }
    }
}
