using Carpool.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ConversationCfg : IEntityTypeConfiguration<ConversationEntity>
    {
        public void Configure(EntityTypeBuilder<ConversationEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);
            }
        }
    }
}
