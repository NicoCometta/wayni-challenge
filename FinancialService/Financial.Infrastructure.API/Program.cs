using Amazon.S3;
using Amazon.SQS;
using Financial.Application.Adapters.Configs;
using Financial.Domain.Entities;
using Financial.Domain.Persistance;
using Financial.Domain.Persistance.Repositories;
using Financial.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;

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

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
