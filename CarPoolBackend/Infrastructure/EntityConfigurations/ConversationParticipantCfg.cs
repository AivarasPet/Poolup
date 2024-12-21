using Carpool.Infrastructure.Entities;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Carpool.Infrastructure.EntityConfigurations
{
    public class ConversationParticipantCfg
        : IEntityTypeConfiguration<ConversationParticipantEntity>
    {
        public void Configure(EntityTypeBuilder<ConversationParticipantEntity> builder)
        {
            {
                // Primary key
                builder.HasKey(t => t.Id);
            }
        }
    }
}
