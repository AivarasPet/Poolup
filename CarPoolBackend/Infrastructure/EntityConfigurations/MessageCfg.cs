using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class MessageCfg : IEntityTypeConfiguration<MessageEntity>
    {
        public void Configure(EntityTypeBuilder<MessageEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);

                builder.Property(t => t.Id).ValueGeneratedNever();
                builder.Property(t => t.Content).IsUnicode(true).HasMaxLength(1000);
                builder.Property(t => t.SenderId).IsRequired(true);
            }
        }
    }
}
