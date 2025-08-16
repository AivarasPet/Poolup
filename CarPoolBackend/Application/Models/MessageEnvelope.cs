namespace Carpool.Application.Models
{
    public class MessageEnvelope<TValue>
    {
        public string Topic { get; set; } = string.Empty;
        public string MessageId { get; set; } = string.Empty; // Abstract representation of partition+offset
        public TValue Content { get; set; } = default!;
        public IDictionary<string, string>? Metadata { get; set; }
    }
}