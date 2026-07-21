using Financial.Domain.Events;

namespace Financial.Application.Services.Events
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
