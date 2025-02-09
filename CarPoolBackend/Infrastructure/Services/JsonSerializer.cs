using Confluent.Kafka;

namespace Carpool.Infrastructure.Services
{
    public class JsonSerializer<T> : ISerializer<T>
    {
        public byte[]? Serialize(T data, SerializationContext context)
        {
            if (data == null) return null;

            return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(data);
        }
    }
}
