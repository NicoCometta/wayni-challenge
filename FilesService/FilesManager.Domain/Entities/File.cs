using Amazon.DynamoDBv2.DataModel;
using Microsoft.AspNetCore.Http;

namespace FilesManager.Domain.Entities
{
    [DynamoDBTable("Files")]
    public class File : IEntityBase
    {
        public File(IFormFile file, string userMail)
        {
            var id = Guid.NewGuid();

            Id = id;
            Name = $"{id}_{file.FileName}";
            Path = file.FileName;
            DateUploaded = DateTime.UtcNow;
            UserMail = userMail;
        }

        [DynamoDBHashKey]
        public Guid Id { get; set; }
        [DynamoDBProperty]
        public string Name { get; set; }
        [DynamoDBProperty]
        public string Path { get; set; } = string.Empty;
        [DynamoDBProperty]
        public DateTime DateUploaded { get; set; }
        [DynamoDBProperty]
        public string UserMail { get; set; }
    }
}