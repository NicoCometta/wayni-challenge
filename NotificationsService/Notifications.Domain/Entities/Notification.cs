namespace Notifications.Domain.Entities
{
    public class Notification : IEntityBase
    {
        public Guid Id { get; set; }
        public DateOnly Date { get; set; }
        public bool SentIt { get; set; }
        public string UserMail { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
