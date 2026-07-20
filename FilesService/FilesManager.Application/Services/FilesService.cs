using FilesManager.Domain.Services;
using FilesManager.Domain.Persistance;
using File = FilesManager.Domain.Entities.File;
using Microsoft.AspNetCore.Http;
using FilesManager.Application.Adapters;

namespace FilesManager.Application.Services
{
    public class FilesService : BaseService<File>, IFilesService
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IEventsPublisher _eventsPublisher;

        public FilesService(IUnitOfWork<ApplicationDbContext> unitOfWork, ICloudStorageService cloudStorageService, IEventsPublisher eventsPublisher) : base(unitOfWork)
        {
            _cloudStorageService = cloudStorageService;
            _eventsPublisher = eventsPublisher;
        }

        public async Task UploadAsync(string userMail, IFormFile file)
        {
            // Validate the file (e.g., check size, type, etc.)
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("El archivo no puede estar vacío.");
            }

            if (userMail == null || userMail.Trim() == "")
            {
                throw new ArgumentException("El correo del usuario no puede estar vacío.");
            }

            var fileId = Guid.NewGuid();
            var newFile = new File
            {
                Id = fileId,
                Name = $"{fileId}_{file.FileName}",
                UserMail = userMail
            };

            UnitOfWork.Repository<File>().Add(newFile);
            UnitOfWork.Commit();

            try
            {
                // Upload the file to the cloud storage
                var fileStream = file.OpenReadStream();
                await _cloudStorageService.UploadAsync(newFile.Id, file);
            }
            catch (Exception)
            {

                throw;
            }

            //Generate domain event to notify the user that the file has been uploaded successfully
            var fileUploadedEvent = new FileUploadedEvent(newFile.Id, newFile.Name, newFile.UserMail);

            await _eventsPublisher.PublishAsync(fileUploadedEvent);
        }
    }
}
