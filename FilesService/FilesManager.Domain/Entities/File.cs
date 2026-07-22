using Microsoft.AspNetCore.Http;

namespace FilesManager.Domain.Entities
{
    public class File : IEntityBase
    {
        public File() { }
        public File(IFormFile file, string userMail)
        {
            var id = Guid.NewGuid();

            Id = id;
            Name = $"{id}_{file.FileName}";
            Path = file.FileName;
            DateUploaded = DateTime.UtcNow;
            UserMail = userMail;
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; } = string.Empty;
        public DateTime DateUploaded { get; set; }
        public string UserMail { get; set; }
    }
}