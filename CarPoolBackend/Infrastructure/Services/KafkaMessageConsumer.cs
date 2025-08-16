using Carpool.Application.Interfaces.Services;
using Carpool.Application.Models;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Services
{
    public class KafkaMessageConsumer<TKey, TValue> : IMessageConsumer<TValue>
    {
        private readonly IConsumer<TKey, TValue> _consumer;
        private readonly ILogger<KafkaMessageConsumer<TKey, TValue>> _logger;
        private readonly Dictionary<MessageEnvelope<TValue>, ConsumeResult<TKey, TValue>> _resultMap = new();

        public KafkaMessageConsumer(ConsumerConfig config, ILogger<KafkaMessageConsumer<TKey, TValue>> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _consumer = new ConsumerBuilder<TKey, TValue>(config).Build();
        }

        public void Subscribe(string topic)
        {
            _consumer.Subscribe(topic);
            _logger.LogInformation("Subscribed to topic: {Topic}", topic);
        }

        public MessageEnvelope<TValue>? Consume(TimeSpan timeout)
        {
            var kafkaResult = _consumer.Consume(timeout);
            if (kafkaResult == null) return null;

            var messageEnvelope = new MessageEnvelope<TValue>
            {
                Topic = kafkaResult.Topic,
                MessageId = $"{kafkaResult.Partition}:{kafkaResult.Offset}",
                Content = kafkaResult.Message.Value,
                Metadata = kafkaResult.Message.Headers?.ToDictionary(h => h.Key, h => Convert.ToBase64String(h.GetValueBytes()))
            };

            _resultMap[messageEnvelope] = kafkaResult;
            return messageEnvelope;
        }

        public void Commit(MessageEnvelope<TValue> messageEnvelope)
        {
            if (_resultMap.TryGetValue(messageEnvelope, out var kafkaResult))
            {
                _consumer.Commit(kafkaResult);
                _resultMap.Remove(messageEnvelope);
            }
        }

        public void Close()
        {
            _consumer.Close();
        }

        public void Dispose()
        {
            _consumer?.Dispose();
        }
    }
}