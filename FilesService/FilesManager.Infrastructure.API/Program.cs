using Amazon.S3;
using Amazon.SQS;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using FilesManager.Application.Services;
using FilesManager.Domain.Persistance;
using FilesManager.Domain.Persistance.Repositories;
using FilesManager.Infrastructure.ExternalServices;
using FilesManager.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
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

            builder.Services.AddDefaultAWSOptions(awsOptions);
            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddAWSService<IAmazonSQS>();
            
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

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
