using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FilesManager.Infrastructure.ExternalServices
{
    public class S3StorageService : ICloudStorageService
    {
        private static readonly RegionEndpoint bucketRegion = RegionEndpoint.USEast1;
        private readonly IAmazonS3 _s3Client;
        private AwsConfig _configurations;
        private readonly ILogger<S3StorageService> _logger;

        public S3StorageService(IAmazonS3 s3Client, IOptions<AwsConfig> configurations, ILogger<S3StorageService> logger)
        {
            _s3Client = s3Client;
            _configurations = configurations.Value;
            _logger = logger;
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
                    BucketName = _configurations.BucketName,
                    ContentType = file.ContentType,
                    //CannedACL = S3CannedACL.Private // Ajusta según tus necesidades
                };

                _logger.LogInformation($"Subiendo '{file.FileName}' a S3 bucket '{_configurations.BucketName}'...");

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
