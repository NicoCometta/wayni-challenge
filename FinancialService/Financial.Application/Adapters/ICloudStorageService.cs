using Microsoft.AspNetCore.Http;

namespace FilesManager.Application.Adapters
{
    public interface ICloudStorageService
    {
        Task<IFormFile> DownloadAsync(Guid fileId);
    }
}
