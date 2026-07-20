using FilesManager.Domain.Events;

namespace FilesManager.Application.Services
{
    public class FileUploadedEvent : IEvent
    {
        public FileUploadedEvent(Guid id, string name, string userMail)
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