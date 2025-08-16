using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Services
{
    public class MessageProcessor : IMessageProcessor
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<MessageProcessor> _logger;

        public MessageProcessor(IServiceScopeFactory serviceScopeFactory, ILogger<MessageProcessor> logger)
        {
            _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task ProcessMessagesAsync(IEnumerable<Message> messages, CancellationToken cancellationToken = default)
        {
            if (!messages.Any())
            {
                _logger.LogDebug("No messages to process");
                return;
            }

            using var scope = _serviceScopeFactory.CreateScope();
            var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();
            var externalEventProducer = scope.ServiceProvider.GetRequiredService<IExternalEventProducer<Message>>();

            // Insert messages into database
            await messageRepository.InsertMessagesAsync(messages);

            // Publish notification events
            foreach (var message in messages)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await externalEventProducer.ProduceEventAsync(ExternalEvent.MessageNotification, message);
            }

            _logger.LogDebug("Successfully processed {MessageCount} messages", messages.Count());
        }
    }
}