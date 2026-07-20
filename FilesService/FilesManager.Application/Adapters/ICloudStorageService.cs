using Microsoft.AspNetCore.Http;

namespace FilesManager.Application.Adapters
{
    public interface ICloudStorageService
    {
        public Task UploadAsync(Guid key, IFormFile fileContent);
    }
}
