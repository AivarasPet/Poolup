using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;

namespace CarPool.IntegrationTests.Infrastructure;

public class MockExternalEventProducer : IExternalEventProducer<Message>
{
    public void ProduceEvent(ExternalEvent externalEvent, Message message)
    {
        // Mock implementation - do nothing
        // In real implementation this would publish to Kafka
    }

    public Task ProduceEventAsync(ExternalEvent externalEvent, Message message)
    {
        // Mock implementation - do nothing
        // In real implementation this would publish to Kafka
        return Task.CompletedTask;
    }
}