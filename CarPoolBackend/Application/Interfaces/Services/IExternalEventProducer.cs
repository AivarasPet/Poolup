using Carpool.Domain.Enum;

namespace Carpool.Application.Interfaces.Services
{
    // Represents producer for event streaming platforms like Apache Kafka or RabbitMQ
    public interface IExternalEventProducer<T> 
    {
        public void ProduceEvent(ExternalEvent externalEvent, T message);
        public Task ProduceEventAsync(ExternalEvent externalEvent, T message);
    }
}
