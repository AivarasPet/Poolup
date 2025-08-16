namespace Carpool.Domain.Enum
{
    public enum ExternalEvent
    {
        None = 0,
        UserMessage = 1,
        MessageNotification = 2,
        UserMessageDeadLetterQueue = 3,
    }
}
