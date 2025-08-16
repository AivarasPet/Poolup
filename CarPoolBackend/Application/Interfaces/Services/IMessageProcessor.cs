using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Services
{
    public interface IMessageProcessor
    {
        Task ProcessMessagesAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default);
    }
}