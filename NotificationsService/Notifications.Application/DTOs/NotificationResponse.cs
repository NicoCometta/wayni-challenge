using Notifications.Domain.DTOs;
using Notifications.Domain.Entities;

namespace Notifications.Application.DTOs
{
    public class NotificationResponse : IDto
    {
        public NotificationResponse() { }

        public NotificationResponse(Notification notification)
        {
            Date = DateOnly.FromDateTime(notification.CreatedAt);
            SentIt = notification.SentIt;
            UserMail = notification.UserMail;
            EventType = notification.EventType;
            CreatedAt = notification.CreatedAt;
        }

        public DateOnly Date { get; set; }
        public bool SentIt { get; set; }
        public string UserMail { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
