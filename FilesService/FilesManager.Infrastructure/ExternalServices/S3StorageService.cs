using Amazon.S3;
using Amazon.S3.Model;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FilesManager.Infrastructure.ExternalServices
{
    public class S3StorageService : ICloudStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly ILogger<S3StorageService> _logger;
        private readonly IConfiguration _configuration;

        public S3StorageService(IAmazonS3 s3Client, 
            ILogger<S3StorageService> logger, 
            IConfiguration configuration)
        {
            _s3Client = s3Client;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task UploadAsync(Guid key, IFormFile file)
        {
            try
            {
                var fileContent = file.OpenReadStream();

                var putRequest = new PutObjectRequest
                {
                    InputStream = fileContent,
                    Key = key.ToString(),
                    BucketName = _configuration[EnvironmentVariables.AwsBucketName],
                    ContentType = file.ContentType,
                    //CannedACL = S3CannedACL.Private // Ajusta según tus necesidades
                };

                _logger.LogInformation($"Subiendo '{file.FileName}' a S3 bucket '{_configuration[EnvironmentVariables.AwsBucketName]}'...");

                await _s3Client.PutObjectAsync(putRequest);

                _logger.LogInformation("✅ Archivo subido correctamente.");
            }
            catch (AmazonS3Exception e)
            {
                _logger.LogError($"Error de S3: {e.Message}");
            }
            catch (Exception e)
            {
                _logger.LogError($"Error general: {e.Message}");
            }
        }
    }
}
