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
            builder.HasKey(t => t.Id);
            builder.Property(i => i.IsEmailVerified).IsRequired().HasDefaultValue(false);
            builder.Property(i => i.IsPhoneVerified).IsRequired().HasDefaultValue(false);

            builder
                .HasOne(u => u.Info)
                .WithOne(i => i.User)
                .HasForeignKey<UserInfoEntity>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
