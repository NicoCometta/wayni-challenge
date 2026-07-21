using FilesManager.Application.Adapters;
using Financial.Application.Adapters;
using Financial.Application.Services.Events;
using Financial.Application.Services.Helpers;
using Financial.Domain.Entities;
using Financial.Domain.Events;
using Financial.Domain.Persistance;
using Financial.Domain.Services;
using Microsoft.Extensions.Logging;
using Template.Domain.Services;

namespace Financial.Application.Services
{
    public class DebtorService : BaseService<Debtor>, IDebtorService
    {
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ILogger<DebtorService> _logger;
        private readonly IEventsPublisher _eventsPublisher;

        public DebtorService(IUnitOfWork<ApplicationDbContext> unitOfWork, ICloudStorageService cloudStorageService, IEventsPublisher eventsPublisher, ILogger<DebtorService> logger)
            : base(unitOfWork)
        {
            _cloudStorageService = cloudStorageService;
            _logger = logger;
            _eventsPublisher = eventsPublisher;
        }

        public async Task ProcessFileUploadedEventAsync(IEvent @event, CancellationToken cancellationToken = default)
        {
            var fileUploadedEvent = @event as FileUploadedEvent;
            if (fileUploadedEvent == null)
            {
                throw new ArgumentException("Invalid event type", nameof(@event));
            }

            var file = await _cloudStorageService.DownloadAsync(fileUploadedEvent.FileId);
            if (file == null)
            {
                throw new ArgumentException($"File with ID {fileUploadedEvent.FileId} not found in cloud storage");
            }

            var debtorList = await FileProcessorHelper.ProcesarArchivoAsync(file);

            SaveDebtors(debtorList);

            //Generate domain event to notify the user that the file has been uploaded successfully
            var processedFileEvent = new ProcessedFileEvent(fileUploadedEvent.FileId, fileUploadedEvent.FileName, fileUploadedEvent.UserMail);

            await _eventsPublisher.PublishAsync(processedFileEvent);
        }

        public Task<Debtor?> GetDebtorByCuilAsync(string cuil)
        {
            var result = _unitOfWork.Repository<Debtor>().GetAll().FirstOrDefault(d => d.Cuil == cuil);

            return Task.FromResult(result);
        }

        public Task<List<Debtor>> GetTopDebtorByAsync(int quantity)
        {
            var result = _unitOfWork.Repository<Debtor>().GetAll()
                .OrderByDescending(d => d.Amount)
                .Take(quantity);

            return Task.FromResult(result.ToList());
        }

        private void SaveDebtors(IEnumerable<Debtor> debtorList)
        {
            foreach (var debtor in debtorList)
            {
                var existingDebtor = _unitOfWork.Repository<Debtor>().GetAll().FirstOrDefault(d => d.Cuil == debtor.Cuil);
                if (existingDebtor != null)
                {
                    existingDebtor.FinancialEntity = debtor.FinancialEntity;
                    existingDebtor.Amount = debtor.Amount;

                    base.Update(existingDebtor);
                }
                else
                {
                    // Add new debtor
                    base.Create(debtor);
                }
            }

            base.SaveChanges();
        }
    }
}
