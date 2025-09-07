using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.Options;
using CarPool.Api.SignalR;
using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace CarPool.Api.BackgroundServices
{
    public class MessageNotificationSender : BackgroundService, IDisposable
    {
        private readonly ILogger<MessageNotificationSender> _logger;
        private readonly KafkaOptions _kafkaOptions;
        private readonly IHubContext<NotifyHub> _hubContext;
        private readonly ConversationParticipantCache _conversationParticipantCache;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly SemaphoreSlim _semaphore;
        private const string GroupId = "messageNotificationSender";
        private const string SignalRNotificationMethodName = "message-notification";
        private const int MaxConcurrentWorkers = 5;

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
            IServiceScopeFactory serviceScopeFactory,
            ILogger<MessageNotificationSender> logger)
        {
            _kafkaOptions = kafkaOptions.Value;
            _hubContext = hubContext;
            _conversationParticipantCache = conversationParticipantCache;
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _semaphore = new SemaphoreSlim(MaxConcurrentWorkers, MaxConcurrentWorkers);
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
                            // Process message with semaphore concurrency control
                            _ = Task.Run(async () => await ProcessMessageWithSemaphoreAsync(message, stoppingToken), stoppingToken);
                        }           
                    }
                    // No message available - this is normal when polling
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

        private async Task ProcessMessageWithSemaphoreAsync(Message message, CancellationToken cancellationToken)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                await ProcessMessageNotificationAsync(message, cancellationToken);
            }
            finally
            {
                _semaphore.Release();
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
                        _logger.LogInformation("Attempting Firebase notification to user {userId} for message {messageId}", userId, message.Id);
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
                // Create MessageResponseDto with IsMine property set correctly
                var messageDto = new MessageResponseDto(
                    message.Id,
                    message.Content,
                    message.SenderId,
                    message.MessageType,
                    message.Timestamp,
                    message.ConversationId,
                    message.SenderId == userId  // IsMine is true if the receiving user is the sender
                );

                await _hubContext.Clients
                    .User(userId.ToString())
                    .SendAsync(SignalRNotificationMethodName, messageDto, cancellationToken);
                    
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
                _logger.LogInformation("TEMP: Starting Firebase notification process for user {userId}, message {messageId}", userId, message.Id);
                
                using var scope = _serviceScopeFactory.CreateScope();
                var firebaseService = scope.ServiceProvider.GetService<IFirebaseNotificationService>();
                
                if (firebaseService == null)
                {
                    _logger.LogWarning("TEMP: Firebase notification service not available, skipping push notification for user {userId}", userId);
                    return;
                }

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
                _logger.LogInformation("TEMP: Calling Firebase SendNotificationToUserAsync for user {userId}", userId);
                var success = await firebaseService.SendNotificationToUserAsync(
                    userId, 
                    title, 
                    body, 
                    data);

                if (success)
                {
                    _logger.LogInformation("TEMP: Firebase push notification SUCCESS for user {userId} for message {messageId}", userId, message.Id);
                }
                else
                {
                    _logger.LogWarning("TEMP: Firebase push notification FAILED for user {userId} for message {messageId}", userId, message.Id);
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

        public new void Dispose()
        {
            _semaphore?.Dispose();
            base.Dispose();
        }
    }
}
