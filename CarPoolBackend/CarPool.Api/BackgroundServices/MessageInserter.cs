namespace CarPool.Api.BackgroundServices
{
    using Carpool.Application.Interfaces.Repositories;
    using Carpool.Application.Objects;
    using Carpool.Domain.DomainObjects;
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

    namespace CarPool.Api.BackgroundServices
    {
        public class MessageInserter : BackgroundService
        {
            private readonly ILogger<MessageInserter> _logger;
            private readonly IServiceScopeFactory _serviceScopeFactory;
            private readonly KafkaOptions _kafkaOptions;

            private const string GroupId = "messageInserter";

            // Configurable batch size and timeout
            private const int BatchSize = 100; // Number of messages in a batch
            private static readonly TimeSpan BatchTimeout = TimeSpan.FromSeconds(5);
            private static readonly TimeSpan ConsumeTimeout = TimeSpan.FromMilliseconds(100);

            public MessageInserter(IServiceScopeFactory serviceScopeFactory, IOptions<KafkaOptions> kafkaOptions, ILogger<MessageInserter> logger)
            { 
                _serviceScopeFactory = serviceScopeFactory;
                _kafkaOptions = kafkaOptions.Value;
                _logger = logger;
            }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                try
                {
                    await Task.Delay(100);

                    var config = new ConsumerConfig
                    {
                        BootstrapServers = _kafkaOptions.BootstrapServers,
                        GroupId = GroupId,
                        AutoOffsetReset = AutoOffsetReset.Latest
                    };

                    using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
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

                            // Check if batch conditions are met
                            if (messageQueue.Count >= BatchSize ||
                                (messageQueue.Count > 0 && DateTime.UtcNow - lastFlushTime > BatchTimeout))
                            {
                                await ProcessBatchAsync(messageQueue, consumer, stoppingToken);
                                lastFlushTime = DateTime.UtcNow;
                            }

                        }
                    }
                    catch (OperationCanceledException)
                    {
                        _logger.LogInformation("Kafka consumer was canceled.");
                    }
                    finally
                    {
                        // Process remaining messages on shutdown
                        if (messageQueue.Count > 0)
                        {
                            await ProcessBatchAsync(messageQueue, consumer, stoppingToken);
                        }
                        consumer.Close();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running MessageInserter.");
                }
            }

            private async Task ProcessBatchAsync(
                List<ConsumeResult<Ignore, string>> messageQueue,
                IConsumer<Ignore, string> consumer,
                CancellationToken stoppingToken)
            {
                _logger.LogTrace($"Processing batch of {messageQueue.Count} messages...");

                using var scope = _serviceScopeFactory.CreateScope();

                var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();


                // Extract messages to be inserted
                var messages = new List<Message>();
                foreach (var message in messageQueue)
                {
                    var parsed = JsonSerializer.Deserialize<Message>(message.Message.Value);
                    if (parsed != null)
                    {
                        messages.Add(parsed);
                    }
                }

                await messageRepository.InsertMessagesAsync(messages);

                messageQueue.Clear();

                foreach (var message in messageQueue)
                {
                    consumer.Commit(message);
                }
            }
        }
    }
}

