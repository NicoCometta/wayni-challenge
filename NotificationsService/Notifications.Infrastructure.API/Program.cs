using Amazon.S3;
using Amazon.SimpleEmail;
using Amazon.SQS;
using Microsoft.OpenApi;
using Notifications.Application.Services;
using Notifications.Domain.Entities;
using Notifications.Domain.Persistance;
using Notifications.Domain.Persistance.Repositories;
using Notifications.Domain.Services;
using Notifications.Infrastructure.ExternalServices;
using Notifications.Infrastructure.Persistance.Repositories;

namespace Notifications.Infrastructure.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Notifications API",
                    Version = "v1",
                    Description = "Documentación automática de la API"
                });
            });

            var awsOptions = builder.Configuration.GetAWSOptions();

            builder.Services.AddDefaultAWSOptions(awsOptions);

            // Configuración explícita para S3
            builder.Services.AddSingleton<IAmazonS3>(sp =>
            {
                var config = new AmazonS3Config
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true,
                    ForcePathStyle = true
                };

                return new AmazonS3Client(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });

            // Configuración explícita para SQS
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

            builder.Services.AddSingleton<IAmazonSimpleEmailService>(sp =>
            {
                var config = new AmazonSimpleEmailServiceConfig
                {
                    ServiceURL = builder.Configuration["AWS_ENDPOINT"],
                    UseHttp = true
                    // SES no necesita ForcePathStyle, solo el endpoint
                };

                return new AmazonSimpleEmailServiceClient(
                    builder.Configuration["AWS_ACCESS_KEY_ID"],
                    builder.Configuration["AWS_SECRET_ACCESS_KEY"],
                    config
                );
            });

            //builder.Services.Configure<AwsConfig>(builder.Configuration.GetSection("AwsConfigurations"));
            //builder.Services.Configure<AwsSQSConfig>(builder.Configuration.GetSection("AwsSQSService"));

            builder.Services.AddDbContext<ApplicationDbContext>();

            builder.Services.AddScoped<IUnitOfWork<ApplicationDbContext>, Persistance.UnitOfWork>();
            builder.Services.AddScoped<IRepositoryAsync<Notification>, NotificationsRepository>();
            builder.Services.AddScoped<INotificationsService, NotificationsService>();
            
            builder.Services.AddHostedService<SQSEventsListener>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
