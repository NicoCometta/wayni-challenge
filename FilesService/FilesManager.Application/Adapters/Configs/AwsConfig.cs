namespace FilesManager.Application.Adapters.Configs
{
    public class AwsConfig
    {
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string BucketName { get; set; }
        public string BucketRegion { get; set; }
    }
}
