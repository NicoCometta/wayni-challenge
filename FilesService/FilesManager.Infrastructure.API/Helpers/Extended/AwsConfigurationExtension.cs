using Amazon.Extensions.NETCore.Setup;
using Amazon.S3;
using Amazon.SQS;

namespace FilesManager.Infrastructure.API.Helpers.Extended
{
    public static class AwsConfigurationExtension
    {
        public static void ConfigureAws(this WebApplicationBuilder builder)
        {
            // * Configuración de AWS (Opcional si usas nombres estándar)
            // El SDK lee automáticamente AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY, AWS_REGION del entorno.
            // Solo necesitas especificar configuraciones no estándar como ENDPOINT o FORCE_PATH_STYLE.
            var awsOptions = new AWSOptions
            {
                Region = Amazon.RegionEndpoint.GetBySystemName(builder.Configuration["AWS_REGION"])
            };

            builder.Services.AddDefaultAWSOptions(awsOptions);

            builder.Services.AddSingleton<IAmazonS3>(sp =>
            {
                var config = new AmazonS3Config
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true,
                    ForcePathStyle = bool.Parse(builder.Configuration["AWS_FORCE_PATH_STYLE"] ?? "true")
                };

                return new AmazonS3Client(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });

            builder.Services.AddSingleton<IAmazonSQS>(sp =>
            {
                var config = new AmazonSQSConfig
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true
                };

                return new AmazonSQSClient(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });
        }
    }
}
