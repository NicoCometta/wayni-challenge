namespace Notifications.Application.Adapters.Configs
{
    public class AwsSESConfig
    {
        public string BucketName { get; set; } = string.Empty;
        public string BucketRegion { get; set; } = string.Empty;
        public string SenderEmail { get; internal set; }
        public string RecipientEmail { get; internal set; }
    }
}
