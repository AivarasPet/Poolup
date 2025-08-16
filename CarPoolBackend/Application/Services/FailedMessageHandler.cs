using Carpool.Application.Interfaces.Services;
using Carpool.Application.Models;
using Carpool.Domain.Enum;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Carpool.Application.Services
{
    public class FailedMessageHandler : IFailedMessageHandler
    {
        private readonly IExternalEventProducer<string> _externalEventProducer;
        private readonly ILogger<FailedMessageHandler> _logger;

        public FailedMessageHandler(
            IExternalEventProducer<string> externalEventProducer, 
            ILogger<FailedMessageHandler> logger)
        {
            _externalEventProducer = externalEventProducer ?? throw new ArgumentNullException(nameof(externalEventProducer));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task HandleFailedMessageAsync(
            MessageEnvelope<string> messageEnvelope, 
            Exception exception, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var dlqMessage = CreateDeadLetterMessage(messageEnvelope, exception);
                await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessageDeadLetterQueue, dlqMessage);

                _logger.LogWarning("Sent message to DLQ - MessageId: {MessageId}, Error: {Error}", 
                    messageEnvelope.MessageId, exception.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send message to DLQ for MessageId {MessageId}", messageEnvelope.MessageId);
            }
        }

        private static string CreateDeadLetterMessage(MessageEnvelope<string> messageEnvelope, Exception exception)
        {
            var dlqPayload = new
            {
                OriginalTopic = messageEnvelope.Topic,
                OriginalMessageId = messageEnvelope.MessageId,
                OriginalValue = messageEnvelope.Content,
                ErrorMessage = exception.Message,
                ErrorType = exception.GetType().Name,
                StackTrace = exception.StackTrace,
                FailedAt = DateTime.UtcNow,
                Metadata = messageEnvelope.Metadata
            };

            return JsonSerializer.Serialize(dlqPayload);
        }
    }
}