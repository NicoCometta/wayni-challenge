using Amazon.SimpleEmail;
using Amazon.SQS;
using Microsoft.OpenApi;
using Notifications.Application.Adapters;
using Notifications.Application.Adapters.Configs;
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

            builder.Services.AddAWSService<IAmazonSQS>();
            builder.Services.AddAWSService<IAmazonSimpleEmailService>();

            builder.Services.Configure<AwsConfig>(builder.Configuration.GetSection("AwsConfigurations"));
            builder.Services.Configure<AwsSQSConfig>(builder.Configuration.GetSection("AwsSQSService"));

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
