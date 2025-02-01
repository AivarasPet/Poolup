using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class UserPhotoCfg : IEntityTypeConfiguration<UserPhotoEntity>
    {
        public void Configure(EntityTypeBuilder<UserPhotoEntity> builder)
        {
            // Primary key
            builder.HasKey(up => up.UserId);

            // Default value for UploadDate (PostgreSQL uses NOW() for UTC timestamp)
            builder.Property(up => up.UploadDate)
                   .HasDefaultValueSql("NOW()");
        }
    }
}
