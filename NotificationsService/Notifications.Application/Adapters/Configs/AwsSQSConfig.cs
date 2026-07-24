namespace Notifications.Application.Adapters.Configs
{
    public class AwsSQSConfig
    {
        public string UploadedQueueName { get; set; } = string.Empty;
        public string ProcessedQueueName { get; set; } = string.Empty;
    }
}
