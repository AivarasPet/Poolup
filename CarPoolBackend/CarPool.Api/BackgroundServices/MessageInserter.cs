namespace CarPool.Api.BackgroundServices
{
    using Carpool.Application.Interfaces;
    using Carpool.Application.Interfaces.Repositories;
    using Carpool.Application.Interfaces.Services;
    using Carpool.Application.Objects;
    using Carpool.Domain.DomainObjects;
    using Carpool.Domain.Enum;
    using Confluent.Kafka;
    using global::CarPool.Api.Options;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    public class MessageInserter : BackgroundService
    {
        private readonly ILogger<MessageInserter> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly KafkaOptions _kafkaOptions;

        private const string GroupId = "messageInserter";
        private const int BatchSize = 100;

        private ConsumerConfig _config = new ConsumerConfig
        {
            GroupId = GroupId,
            AutoOffsetReset = AutoOffsetReset.Latest,
            EnableAutoCommit = false
        };

        private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan ConsumeTimeout = TimeSpan.FromMilliseconds(100);

        public MessageInserter(IServiceScopeFactory serviceScopeFactory, IOptions<KafkaOptions> kafkaOptions, ILogger<MessageInserter> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _kafkaOptions = kafkaOptions.Value;
            _logger = logger;
            _config.BootstrapServers = _kafkaOptions.BootstrapServers;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(100, stoppingToken);

            using var consumer = new ConsumerBuilder<Ignore, string>(_config).Build();
            consumer.Subscribe(ExternalEventDestinations.MessagesToInsert);

            var messageQueue = new List<ConsumeResult<Ignore, string>>();
            var lastFlushTime = DateTime.UtcNow;

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(ConsumeTimeout);
                    if (result != null)
                    {
                        messageQueue.Add(result);
                    }

                    if (ShouldProcessBatch(messageQueue, lastFlushTime))
                    {
                        await ProcessBatchAsync(messageQueue, consumer, stoppingToken);
                        lastFlushTime = DateTime.UtcNow;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in MessageInserter.");
            }
            finally
            {
                await ProcessBatchAsync(messageQueue, consumer, stoppingToken);
                consumer.Close();
            }
        }

        private bool ShouldProcessBatch(List<ConsumeResult<Ignore, string>> messageQueue, DateTime lastFlushTime) =>
            messageQueue.Count >= BatchSize || (messageQueue.Count > 0 && DateTime.UtcNow - lastFlushTime > BatchTimeout);

        private async Task ProcessBatchAsync(List<ConsumeResult<Ignore, string>> messageQueue, IConsumer<Ignore, string> consumer, CancellationToken stoppingToken)
        {
            if (messageQueue.Count == 0) return;

            _logger.LogTrace($"Processing batch of {messageQueue.Count} messages...");

            using var scope = _serviceScopeFactory.CreateScope();
            var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var messages = DeserializeMessages(messageQueue);

            try
            {
                if (messageQueue.Count > 0)
                {
                    await unitOfWork.BeginTransactionAsync();
                    await messageRepository.InsertMessagesAsync(messages);
                    await messageRepository.UpdateSenderLastReadStatusAsync(messages);
                    await unitOfWork.CommitTransactionAsync();
                }

                var externalEventProducer = scope.ServiceProvider.GetRequiredService<IExternalEventProducer<Message>>();

                foreach(var message in messages)
                    await externalEventProducer.ProduceEventAsync(ExternalEvent.MessageNotification, message);

                consumer.Commit(messageQueue[^1]); // Commit only the last offset in the batch
            }
            catch (Exception ex)
            {
                if (messageQueue.Count > 0)
                {
                    await unitOfWork.RollbackTransactionAsync();
                }
                _logger.LogError(ex, "Error inserting messages into repository.");
            }
            finally
            {
                // TODO: Some retry mechanism is defenitely needed
                messageQueue.Clear();
            }
        }

        private List<Message> DeserializeMessages(List<ConsumeResult<Ignore, string>> messageQueue)
        {
            var messages = new List<Message>();

            foreach (var message in messageQueue)
            {
                var parsed = TryDeserializeMessage(message.Message.Value);
                if (parsed != null)
                {
                    messages.Add(parsed);
                }
            }

            return messages;
        }

        private Message? TryDeserializeMessage(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<Message>(json);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, $"Error deserializing message. Message: {json}");
                return null;
            }
        }
    }
}
