using System.Collections.Concurrent;

namespace Carpool.Application.Services
{
    public class ConversationParticipantCache
    {
        public required ConcurrentDictionary<int, HashSet<int>> ConversationParticipants { get; set; }
    }
}
