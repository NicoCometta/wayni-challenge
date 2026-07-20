using Amazon.DynamoDBv2.DataModel;

namespace FilesManager.Domain.Entities
{
    [DynamoDBTable("Files")]
    public class File : IEntityBase
    {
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