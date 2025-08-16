using Carpool.Application.Interfaces.Services;
using Carpool.Application.Models;
using Carpool.Domain.DomainObjects;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Carpool.Application.Services
{
    public class MessageDeserializer : IMessageDeserializer
    {
        private readonly ILogger<MessageDeserializer> _logger;

        public MessageDeserializer(ILogger<MessageDeserializer> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Message? TryDeserialize(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<Message>(json);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing message: {MessageContent}", json);
                return null;
            }
        }

        public IEnumerable<Message> DeserializeValidMessages(IEnumerable<MessageEnvelope<string>> messageEnvelopes)
        {
            var validMessages = new List<Message>();

            foreach (var messageEnvelope in messageEnvelopes)
            {
                var message = TryDeserialize(messageEnvelope.Content);
                if (message != null)
                {
                    validMessages.Add(message);
                }
            }

            return validMessages;
        }
    }
}