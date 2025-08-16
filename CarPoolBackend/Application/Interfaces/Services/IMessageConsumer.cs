using Carpool.Application.Models;

namespace Carpool.Application.Interfaces.Services
{
    public interface IMessageConsumer<TValue> : IDisposable
    {
        void Subscribe(string topic);
        MessageEnvelope<TValue>? Consume(TimeSpan timeout);
        void Commit(MessageEnvelope<TValue> messageEnvelope);
        void Close();
    }
}