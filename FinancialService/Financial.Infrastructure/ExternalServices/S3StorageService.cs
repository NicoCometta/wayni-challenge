using Amazon.S3;
using FilesManager.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class S3StorageService : ICloudStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly AwsS3Config _config;
        private readonly ILogger<S3StorageService> _logger;

        public S3StorageService(IAmazonS3 amazonS3, IOptions<AwsS3Config> options, ILogger<S3StorageService> logger)
        {
            _s3Client = amazonS3;
            _config = options.Value;
            _logger = logger;
        }

        public async Task<IFormFile> DownloadAsync(Guid fileId)
        {
            var getRequest = new Amazon.S3.Model.GetObjectRequest
            {
                BucketName = _config.BucketName,
                Key = fileId.ToString()
            };

            _logger.LogInformation("Downloading file with ID {FileId} from S3 bucket {BucketName}", fileId, _config.BucketName);
            var file = await _s3Client.GetObjectAsync(getRequest);
            if (file == null) {
                throw new FileNotFoundException($"File with ID {fileId} not found in S3 bucket {_config.BucketName}");
            }

            return new FormFile(file.ResponseStream, 0, file.ContentLength, fileId.ToString(), fileId.ToString());
        }
    }
}
