using FilesManager.Domain.Services;
using Microsoft.AspNetCore.Http;

public interface IFilesService //: IService<File>
{
    Task UploadAsync(string userMail, IFormFile file);
}
