using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class UserInfoCfg : IEntityTypeConfiguration<UserInfoEntity>
    {
        public void Configure(EntityTypeBuilder<UserInfoEntity> builder)
        {
            builder.HasKey(i => i.UserId);
            builder.Property(i => i.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.LastName).IsRequired().HasMaxLength(100);
            builder.Property(i => i.Email).IsRequired().HasMaxLength(100).IsUnicode(false);
            builder.Property(i => i.PhoneNumber).HasMaxLength(20).IsUnicode(false);
            builder.Property(i => i.ProfileUrl).HasMaxLength(255);
            builder.Property(i => i.BirthDate).IsRequired();

            builder
                .HasOne(i => i.UserPhoto)
                .WithOne(up => up.UserInfo)
                .HasForeignKey<UserPhotoEntity>(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
