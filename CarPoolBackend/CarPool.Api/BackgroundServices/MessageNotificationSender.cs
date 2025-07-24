using Carpool.Application.Interfaces.Services;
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
        private readonly IFirebaseNotificationService _firebaseNotificationService;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private const string GroupId = "messageNotificationSender";
        private const string SignalRNotificationMethodName = "message-notification";

        private ConsumerConfig _config = new ConsumerConfig
        {
            GroupId = GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        private static readonly TimeSpan ConsumeTimeout = TimeSpan.FromMilliseconds(100);

        public MessageNotificationSender(
            IOptions<KafkaOptions> kafkaOptions, 
            IHubContext<NotifyHub> hubContext, 
            ConversationParticipantCache conversationParticipantCache, 
            IFirebaseNotificationService firebaseNotificationService,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<MessageNotificationSender> logger)
        {
            _kafkaOptions = kafkaOptions.Value;
            _hubContext = hubContext;
            _conversationParticipantCache = conversationParticipantCache;
            _firebaseNotificationService = firebaseNotificationService;
            _serviceScopeFactory = serviceScopeFactory;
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
                            await ProcessMessageNotificationAsync(message, stoppingToken);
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

        private async Task ProcessMessageNotificationAsync(Message message, CancellationToken cancellationToken)
        {
            if (_conversationParticipantCache.ConversationParticipants.TryGetValue(message.ConversationId, out HashSet<int>? userIds))
            {
                var tasks = new List<Task>();
                
                foreach (int userId in userIds)
                {
                    if (userId != message.SenderId)
                    {
                        // Send SignalR notification
                        var signalRTask = SendSignalRNotificationAsync(userId, message, cancellationToken);
                        tasks.Add(signalRTask);
                        
                        // Send Firebase push notification
                        var firebaseTask = SendFirebasePushNotificationAsync(userId, message, cancellationToken);
                        tasks.Add(firebaseTask);
                    }
                }
                
                // Wait for all notification tasks to complete
                await Task.WhenAll(tasks);
            }
            else
            {
                _logger.LogInformation("Conversation {conversationId} was not found in cache", message.ConversationId);
            }
        }

        private async Task SendSignalRNotificationAsync(int userId, Message message, CancellationToken cancellationToken)
        {
            try
            {
                await _hubContext.Clients
                    .User(userId.ToString())
                    .SendAsync(SignalRNotificationMethodName, message, cancellationToken);
                    
                _logger.LogDebug("SignalR notification sent to user {userId} for message {messageId}", userId, message.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send SignalR notification to user {userId} for message {messageId}", userId, message.Id);
            }
        }

        private async Task SendFirebasePushNotificationAsync(int userId, Message message, CancellationToken cancellationToken)
        {
            try
            {
                // Create notification title and body
                var title = "New Message";
                var body = !string.IsNullOrEmpty(message.Content) 
                    ? (message.Content.Length > 100 ? message.Content.Substring(0, 100) + "..." : message.Content)
                    : "You have a new message";

                // Additional data for the notification
                var data = new Dictionary<string, string>
                {
                    {"messageId", message.Id.ToString()},
                    {"conversationId", message.ConversationId.ToString()},
                    {"senderId", message.SenderId.ToString()},
                    {"type", "message"}
                };

                // Send Firebase notification
                var success = await _firebaseNotificationService.SendNotificationToUserAsync(
                    userId, 
                    title, 
                    body, 
                    data);

                if (success)
                {
                    _logger.LogDebug("Firebase push notification sent to user {userId} for message {messageId}", userId, message.Id);
                }
                else
                {
                    _logger.LogWarning("Failed to send Firebase push notification to user {userId} for message {messageId}", userId, message.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending Firebase push notification to user {userId} for message {messageId}", userId, message.Id);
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
