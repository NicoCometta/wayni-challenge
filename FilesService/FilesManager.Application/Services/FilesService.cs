using FilesManager.Application.Adapters;
using FilesManager.Application.Services.Events;
using FilesManager.Domain.Persistance;
using FilesManager.Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using File = FilesManager.Domain.Entities.File;

namespace FilesManager.Application.Services
{
    public class FilesService : BaseService<File>, IFilesService
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IEventsPublisher _eventsPublisher;
        private readonly ILogger<FilesService> _logger;

        public FilesService(IUnitOfWork<ApplicationDbContext> unitOfWork, 
            ICloudStorageService cloudStorageService, 
            IEventsPublisher eventsPublisher,
            ILogger<FilesService> logger) : base(unitOfWork)
        {
            _cloudStorageService = cloudStorageService;
            _eventsPublisher = eventsPublisher;
            _logger = logger;
        }

        public async Task UploadAsync(string userMail, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("El archivo no puede estar vacío.");
                }

                if (userMail == null || userMail.Trim() == "")
                {
                    throw new ArgumentException("El correo del usuario no puede estar vacío.");
                }

                var newFile = new File(file, userMail);

                base.Create(newFile);
                base.SaveChanges();

                var fileStream = file.OpenReadStream();
                await _cloudStorageService.UploadAsync(newFile.Id, file);

                var fileUploadedEvent = new FileUploadedEvent(newFile.Id, newFile.Name, newFile.UserMail);
                await _eventsPublisher.PublishAsync(fileUploadedEvent);

            }
            catch(ArgumentException ex)
            {
                _logger.LogError(ex, "Error when the parameters were validated.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while uploading file.");
                throw;
            }
        }
    }
}
