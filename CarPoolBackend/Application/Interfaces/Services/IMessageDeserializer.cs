using Carpool.Application.Models;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Services
{
    public interface IMessageDeserializer
    {
        Message? TryDeserialize(string json);
        IEnumerable<Message> DeserializeValidMessages(IEnumerable<MessageEnvelope<string>> messageEnvelopes);
    }
}