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
            builder.Property(i => i.Email).HasMaxLength(320).IsUnicode(false);
            builder.Property(i => i.PhoneNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(i => i.FacebookId).HasMaxLength(250).IsUnicode(false).IsRequired(false);
            builder.Property(i => i.DeviceToken).HasMaxLength(255).IsUnicode(false).IsRequired(false);
            builder.Property(i => i.DeviceType).HasMaxLength(20).IsUnicode(false).IsRequired(false);
            builder.Property(i => i.DeviceTokenUpdatedAt).IsRequired(false);
            builder.Property(u => u.IsDeleted).IsRequired().HasDefaultValue(false);
            builder.Property(u => u.DeletedAt).IsRequired(false);

            builder
                .HasOne(u => u.Info)
                .WithOne(i => i.User)
                .HasForeignKey<UserInfoEntity>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
