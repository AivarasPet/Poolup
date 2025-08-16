using Carpool.Application.Interfaces.Services;
using Carpool.Application.Models;
using Carpool.Application.Objects;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CarPool.Api.BackgroundServices
{
    public class MessageInserter : BackgroundService
    {
        private readonly ILogger<MessageInserter> _logger;
        private readonly IMessageConsumer<string> _messageConsumer;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        // Configuration Constants
        private const int BatchSize = 100;
        private const int StartupDelayMs = 100;
        private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan ConsumeTimeout = TimeSpan.FromMilliseconds(100);

        public MessageInserter(
            IMessageConsumer<string> messageConsumer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<MessageInserter> logger)
        {
            _messageConsumer = messageConsumer ?? throw new ArgumentNullException(nameof(messageConsumer));
            _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(StartupDelayMs, stoppingToken);
            
            _messageConsumer.Subscribe(ExternalEventDestinations.MessagesToInsert);

            var messageQueue = new List<MessageEnvelope<string>>();
            var lastFlushTime = DateTime.UtcNow;

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = _messageConsumer.Consume(ConsumeTimeout);
                    if (result != null)
                    {
                        messageQueue.Add(result);
                    }

                    if (ShouldProcessBatch(messageQueue, lastFlushTime))
                    {
                        stoppingToken.ThrowIfCancellationRequested();
                        await ProcessBatchAsync(messageQueue, stoppingToken);
                        lastFlushTime = DateTime.UtcNow;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in MessageInserter");
            }
            finally
            {
                if (messageQueue.Count > 0)
                {
                    await ProcessBatchAsync(messageQueue, stoppingToken);
                }
                _messageConsumer.Close();
            }
        }

        private bool ShouldProcessBatch(List<MessageEnvelope<string>> messageQueue, DateTime lastFlushTime) =>
            messageQueue.Count >= BatchSize || (messageQueue.Count > 0 && DateTime.UtcNow - lastFlushTime > BatchTimeout);

        private async Task ProcessBatchAsync(List<MessageEnvelope<string>> messageQueue, CancellationToken stoppingToken)
        {
            if (messageQueue.Count == 0) return;

            _logger.LogTrace("Processing batch of {MessageCount} messages", messageQueue.Count);

            using var scope = _serviceScopeFactory.CreateScope();
            var messageDeserializer = scope.ServiceProvider.GetRequiredService<IMessageDeserializer>();
            var messageProcessor = scope.ServiceProvider.GetRequiredService<IMessageProcessor>();

            // Try batch processing with retry
            var validMessages = messageDeserializer.DeserializeValidMessages(messageQueue);
            
            var batchSucceeded = await TryBatchWithRetryAsync(
                () => messageProcessor.ProcessMessagesAsync(validMessages, stoppingToken),
                messageQueue.Count,
                stoppingToken);

            if (batchSucceeded)
            {
                _messageConsumer.Commit(messageQueue[^1]);
            }
            else
            {
                // Process messages individually and handle failures
                await ProcessMessagesIndividually(messageQueue, stoppingToken);
            }

            messageQueue.Clear();
        }

        private async Task<bool> TryBatchWithRetryAsync(Func<Task> operation, int messageCount, CancellationToken cancellationToken)
        {
            // First attempt
            try
            {
                await operation();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Batch processing failed for {MessageCount} messages, waiting 3 seconds before retry", messageCount);
            }

            // Wait and retry
            await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);

            try
            {
                await operation();
                _logger.LogInformation("Batch retry succeeded for {MessageCount} messages", messageCount);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Batch retry failed for {MessageCount} messages, will process individually", messageCount);
                return false;
            }
        }

        private async Task ProcessMessagesIndividually(List<MessageEnvelope<string>> messageQueue, CancellationToken stoppingToken)
        {
            var successfulMessages = new List<MessageEnvelope<string>>();

            using var scope = _serviceScopeFactory.CreateScope();
            var messageDeserializer = scope.ServiceProvider.GetRequiredService<IMessageDeserializer>();
            var messageProcessor = scope.ServiceProvider.GetRequiredService<IMessageProcessor>();
            var failedMessageHandler = scope.ServiceProvider.GetRequiredService<IFailedMessageHandler>();

            foreach (var messageEnvelope in messageQueue)
            {
                try
                {
                    var message = messageDeserializer.TryDeserialize(messageEnvelope.Content);
                    if (message == null)
                    {
                        await failedMessageHandler.HandleFailedMessageAsync(messageEnvelope, new JsonException("Failed to deserialize message"), stoppingToken);
                        continue;
                    }

                    await messageProcessor.ProcessMessagesAsync(new[] { message }, stoppingToken);
                    successfulMessages.Add(messageEnvelope);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process individual message {MessageId}", messageEnvelope.MessageId);
                    await failedMessageHandler.HandleFailedMessageAsync(messageEnvelope, ex, stoppingToken);
                }
            }

            // Commit the highest offset from the entire batch (since failures are handled via DLQ)
            if (messageQueue.Count > 0)
            {
                _messageConsumer.Commit(messageQueue[^1]);
                _logger.LogInformation("Processed {Successful}/{Total} messages individually (committed through MessageId {MessageId})", 
                    successfulMessages.Count, messageQueue.Count, messageQueue[^1].MessageId);
            }
        }

        public override void Dispose()
        {
            _messageConsumer?.Dispose();
            base.Dispose();
        }
    }
}
