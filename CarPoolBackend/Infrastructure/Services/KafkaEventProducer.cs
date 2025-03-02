using Carpool.Application.Interfaces.Services;
using Carpool.Domain.Enum;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carpool.Infrastructure.Services
{
    public class KafkaEventProducer<T> : IExternalEventProducer<T>, IDisposable
    {
        private readonly IProducer<string, T> _producer;
        private readonly ILogger<KafkaEventProducer<T>> _logger;

        public KafkaEventProducer(ProducerConfig config, ILogger<KafkaEventProducer<T>> logger)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            // Initialize Kafka producer
            _producer = new ProducerBuilder<string, T>(config)
                .SetValueSerializer(new JsonSerializer<T>())
                .Build();
        }

        public void ProduceEvent(ExternalEvent externalEvent, T message)
        {
            string topic = MapTopic(externalEvent);

            try
            {
                // Produce the event synchronously
                _producer.Produce(topic, new Message<string, T>
                {
                    Value = message
                });
            }
            catch (ProduceException<string, T> ex)
            {
                _logger.LogError(ex, "Error producing message: {Reason}", ex.Error.Reason);
                throw;
            }
        }

        public async Task ProduceEventAsync(ExternalEvent externalEvent, T message)
        {
            string topic = MapTopic(externalEvent);

            try
            {
                // Produce the event asynchronously
                await _producer.ProduceAsync(topic, new Message<string, T>
                {
                    Value = message
                });
            }
            catch (ProduceException<string, T> ex)
            {
                _logger.LogError(ex, "Error producing message: {Reason}", ex.Error.Reason);
                throw;
            }
        }

        private string MapTopic(ExternalEvent externalEvent)
        {
            return externalEvent switch
            {
                ExternalEvent.TripReservationNotification => "trip-reservation-notification",
                ExternalEvent.UserMessage => "user-message",
                ExternalEvent.MessageNotification => "user-message-notifications",
                _ => throw new ArgumentOutOfRangeException(nameof(externalEvent), $"Unknown external event: {externalEvent}")
            };
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}
