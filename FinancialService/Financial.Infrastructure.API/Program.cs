using Amazon.S3;
using Amazon.SQS;
using FilesManager.Application.Adapters;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using Financial.Infrastructure.ExternalServices;
using Financial.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace Financial.Infrastructure.API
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
                    Title = "Financial API",
                    Version = "v1",
                    Description = "Documentación automática de la API"
                });
            });

            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddAWSService<IAmazonSQS>();

            builder.Services.Configure<AwsConfig>(builder.Configuration.GetSection("AwsConfigurations"));
            builder.Services.Configure<AwsSQSConfig>(builder.Configuration.GetSection("AwsSQSService"));
            builder.Services.Configure<AwsS3Config>(builder.Configuration.GetSection("AwsS3Service"));

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IUnitOfWork<ApplicationDbContext>, Persistance.UnitOfWork>();
            builder.Services.AddScoped<IRepositoryAsync<Debtor>, DebtorRepository>();
            builder.Services.AddScoped<IRepositoryAsync<FinancialEntity>, FinancialEntityRepository>();

            builder.Services.AddScoped<ICloudStorageService, S3StorageService>();
            builder.Services.AddScoped<IEventsPublisher, SQSMessagesService>();

            builder.Services.AddHostedService<SQSFileUploadedEventsListener>();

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
