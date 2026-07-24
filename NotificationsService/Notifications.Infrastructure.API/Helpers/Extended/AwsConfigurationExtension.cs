using Amazon;
using Amazon.Extensions.NETCore.Setup;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.SimpleEmail;
using Amazon.SQS;

namespace Notifications.Infrastructure.API.Helpers.Extended
{
    public static class AwsConfigurationExtension
    {
        public static void ConfigureAws(this WebApplicationBuilder builder)
        {
            // * Configuración de AWS (Opcional si usas nombres estándar)
            // El SDK lee automáticamente AWS_ACCESS_KEY_ID, AWS_SECRET_ACCESS_KEY, AWS_REGION del entorno.
            // Solo necesitas especificar configuraciones no estándar como ENDPOINT o FORCE_PATH_STYLE.


            /***************************************
            var awsOptions = new AWSOptions
            {
                Region = RegionEndpoint.GetBySystemName(builder.Configuration["AWS:Region"]),
                Credentials = new BasicAWSCredentials(
                    builder.Configuration["AWS:AccessKey"],
                    builder.Configuration["AWS:SecretKey"]
                )
            };

            // Aplicar ServiceURL manualmente
            var serviceUrl = builder.Configuration["AWS:ServiceURL"];
            if (!string.IsNullOrEmpty(serviceUrl))
            {
                awsOptions.DefaultClientConfig.ServiceURL = serviceUrl;
                awsOptions.DefaultClientConfig.UseHttp = true;
                awsOptions.DefaultClientConfig.ForcePathStyle =
                    bool.Parse(builder.Configuration["AWS:ForcePathStyle"]);
            }

            builder.Services.AddDefaultAWSOptions(awsOptions);
            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddAWSService<IAmazonSimpleNotificationService>();
            builder.Services.AddAWSService<IAmazonSQS>();

            */



            var awsOptions = builder.Configuration.GetAWSOptions();

            builder.Services.AddDefaultAWSOptions(awsOptions);

            // Configuración explícita para SQS
            builder.Services.AddSingleton<IAmazonSQS>(sp =>
            {
                var config = new AmazonSQSConfig
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true,
                };

                return new AmazonSQSClient(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });

            builder.Services.AddSingleton<IAmazonSimpleEmailService>(sp =>
            {
                var config = new AmazonSimpleEmailServiceConfig
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true
                };

                return new AmazonSimpleEmailServiceClient(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });
        }
    }
}
