using Amazon.S3;
using FilesManager.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Financial.Infrastructure.ExternalServices
{
    public class S3StorageService : ICloudStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly IConfiguration _configuration;
        private readonly ILogger<S3StorageService> _logger;

        public S3StorageService(IAmazonS3 amazonS3, IConfiguration configuration, ILogger<S3StorageService> logger)
        {
            _s3Client = amazonS3;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IFormFile> DownloadAsync(Guid fileId)
        {
            var bucketName = _configuration[EnvironmentVariables.AwsBucketName];
            var getRequest = new Amazon.S3.Model.GetObjectRequest
            {
                BucketName = bucketName,
                Key = fileId.ToString()
            };

            _logger.LogInformation("Downloading file with ID {FileId} from S3 bucket {BucketName}", fileId, bucketName);
            var file = await _s3Client.GetObjectAsync(getRequest);
            if (file.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                if (file.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("File with ID {FileId} not found in S3 bucket {BucketName}", fileId, bucketName);
                    throw new FileNotFoundException($"File with ID {fileId} not found in S3 bucket {bucketName}");
                }
                else
                {
                    _logger.LogError("Failed to download file with ID {FileId} from S3 bucket {BucketName}. HTTP Status Code: {StatusCode}", fileId, bucketName, file.HttpStatusCode);
                    throw new Exception($"Failed to download file with ID {fileId} from S3 bucket {bucketName}. HTTP Status Code: {file.HttpStatusCode}");
                }
            }

            return new FormFile(file.ResponseStream, 0, file.ContentLength, fileId.ToString(), fileId.ToString());
        }
    }
}
