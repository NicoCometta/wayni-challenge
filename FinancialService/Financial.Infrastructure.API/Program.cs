using Amazon.S3;
using Amazon.SQS;
using FilesManager.Application.Adapters;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Application.Services;
using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using Financial.Domain.Services;
using Financial.Infrastructure.ExternalServices;
using Financial.Infrastructure.Persistance;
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

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IUnitOfWork<ApplicationDbContext>, Persistance.UnitOfWork>();

            builder.Services.AddScoped<IDebtorService, DebtorService>();
            builder.Services.AddScoped<IFinancialEntitiesService, FinancialEntitiesService>();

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

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<ApplicationDbContext>();

                // Aplica migraciones automáticamente
                context.Database.Migrate();

                // Ejecuta el seeding
                ApplicationDbContextSeed.SeedAsync(context).Wait();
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
