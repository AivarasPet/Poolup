using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ConversationCfg : IEntityTypeConfiguration<ConversationEntity>
    {
        public void Configure(EntityTypeBuilder<ConversationEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);

                builder.Property(t => t.Id)
                    .UseIdentityColumn();
            }
        }
    }
}
