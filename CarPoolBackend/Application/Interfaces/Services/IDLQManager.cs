using Carpool.Application.Models;

namespace Carpool.Application.Interfaces.Services
{
    public interface IFailedMessageHandler
    {
        Task HandleFailedMessageAsync(
            MessageEnvelope<string> messageEnvelope, 
            Exception exception, 
            CancellationToken cancellationToken = default);
    }
}