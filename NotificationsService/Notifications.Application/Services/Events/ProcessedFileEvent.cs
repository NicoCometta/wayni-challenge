using Notifications.Domain.Events;

namespace Notifications.Application.Services.Events
{
    public class ProcessedFileEvent : IEvent
    {
        public ProcessedFileEvent(Guid id, string name, string userMail)
        {
            FileId = id;
            FileName = name;
            UserMail = userMail;
        }

        public Guid FileId { get; }
        public string FileName { get; }
        public string UserMail { get; }
    }
}
