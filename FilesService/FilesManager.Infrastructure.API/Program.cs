using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.S3;
using Amazon.SQS;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using FilesManager.Application.Services;
using FilesManager.Domain.Persistance;
using FilesManager.Domain.Persistance.Repositories;
using FilesManager.Infrastructure.ExternalServices;
using FilesManager.Infrastructure.Persistance.Repositories;
using Microsoft.OpenApi;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Infrastructure.API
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
                    Title = "Files Manager API",
                    Version = "v1",
                    Description = "Documentación automática de la API"
                });
            });

            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddAWSService<IAmazonSQS>();
            builder.Services.AddAWSService<IAmazonDynamoDB>();

            builder.Services.Configure<AwsConfig>(builder.Configuration.GetSection("AwsConfigurations"));
            builder.Services.Configure<AwsSQSConfig>(builder.Configuration.GetSection("AwsSQSService"));
            builder.Services.Configure<AwsS3Config>(builder.Configuration.GetSection("AwsS3Service"));

            builder.Services.AddDbContext<ApplicationDbContext>();
            builder.Services.AddScoped<IDynamoDBContext, DynamoDBContext>();

            builder.Services.AddScoped<IUnitOfWork<ApplicationDbContext>, Persistance.UnitOfWork>();
            builder.Services.AddScoped<IRepositoryAsync<File>, FilesRepository>();

            builder.Services.AddScoped<IFilesService, FilesService>();
            builder.Services.AddScoped<ICloudStorageService, S3StorageService>();
            builder.Services.AddScoped<IEventsPublisher, SQSMessagesService>();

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
