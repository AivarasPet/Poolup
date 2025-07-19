using Carpool.Application.Objects;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using CarPool.Api.Options;
using CarPool.Api.SignalR;
using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace CarPool.Api.BackgroundServices
{
    public class MessageNotificationSender : BackgroundService
    {
        private readonly ILogger<MessageNotificationSender> _logger;
        private readonly KafkaOptions _kafkaOptions;
        private readonly IHubContext<NotifyHub> _hubContext;
        private readonly ConversationParticipantCache _conversationParticipantCache;
        private const string GroupId = "messageNotificationSender";
        private const string SignalRNotificationMethodName = "message-notification";

        private ConsumerConfig _config = new ConsumerConfig
        {
            GroupId = GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        private static readonly TimeSpan ConsumeTimeout = TimeSpan.FromMilliseconds(100);

        public MessageNotificationSender(IOptions<KafkaOptions> kafkaOptions, IHubContext<NotifyHub> hubContext, ConversationParticipantCache conversationParticipantCache, ILogger<MessageNotificationSender> logger)
        {
            _kafkaOptions = kafkaOptions.Value;
            _hubContext = hubContext;
            _conversationParticipantCache = conversationParticipantCache;
            _logger = logger;
            _config.BootstrapServers = _kafkaOptions.BootstrapServers;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(100, stoppingToken);

            using var consumer = new ConsumerBuilder<Ignore, string>(_config).Build();
            consumer.Subscribe(ExternalEventDestinations.MessagesToDeliverAsNotifications);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(ConsumeTimeout);
                    if (result != null && result.Message != null)
                    {
                        Message? message = TryDeserializeMessage(result.Message.Value);
                        if (message != null)
                        {
                            if (_conversationParticipantCache.ConversationParticipants.TryGetValue(message.ConversationId, out HashSet<int>? userids))
                            {
                                foreach (int userId in userids)
                                {
                                    if (userId != message.SenderId)
                                    {
                                        await _hubContext.Clients
                                        .User(userId.ToString())
                                        .SendAsync(SignalRNotificationMethodName, message);
                                    }
                                }
                            }
                            else
                            {
                                _logger.LogInformation("Conversation {conversationId} was not found in cache", message.ConversationId);
                            }
                        }           
                    }
                    else
                    {
                        _logger.LogError("received null message in MessageNotificationSender");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in MessageNotificationSender.");
            }
            finally
            {
                consumer.Close();
            }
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
