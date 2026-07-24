namespace Notifications.Application.Adapters.Configs
{
    public static class EnvironmentVariables
    {
        public static string AspNetCoreEnvironment = "ASPNETCORE_ENVIRONMENT";
        public static string AwsProfile = "AWS_PROFILE";
        public static string AwsRegion = "AWS_REGION";
        public static string AwsAccessKeyId = "AWS_ACCESS_KEY_ID";
        public static string AwsSecretAccessKey = "AWS_SECRET_ACCESS_KEY";
        public static string AwsEndpoint = "AWS_ENDPOINT";
        public static string S3ForcePathStyle = "S3_FORCE_PATH_STYLE";
        public static string AwsBucketName = "S3_BUCKET";
        public static string SqsQueueFileUploaded = "SQS_QUEUE_FILE_UPLOADED";
        public static string SqsQueueFileProcessed = "SQS_QUEUE_FILE_PROCESSED";
        public static string SesEmail = "SES_EMAIL";
        public static string PostgresDb = "POSTGRES_DB";
        public static string PostgresUser = "POSTGRES_USER";
        public static string PostgresPassword = "POSTGRES_PASSWORD";
        public static string PostgresHost = "POSTGRES_HOST";
        public static string PostgresPort = "POSTGRES_PORT";
        public static string ConnectionString = "CONNECTION_STRING";
    }
}
