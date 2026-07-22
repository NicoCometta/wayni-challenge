using Amazon.SimpleEmail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notifications.Application.Adapters.Configs;
using Notifications.Application.Services.Events;
using Notifications.Domain.Entities;
using Notifications.Domain.Events;
using Notifications.Domain.Persistance;
using Notifications.Domain.Services;

namespace Notifications.Application.Services
{
    public class NotificationsService : BaseService<Notification>, INotificationsService
    {
        private readonly IAmazonSimpleEmailService _sesClient;
        private readonly AwsSESConfig _sesSettings;
        private readonly ILogger<NotificationsService> _logger;

        public NotificationsService(IUnitOfWork<ApplicationDbContext> unitOfWork, 
            IAmazonSimpleEmailService amazonSimpleEmailService, 
            IOptions<AwsSESConfig> options,
            ILogger<NotificationsService> logger)
            : base(unitOfWork)
        {
            _sesClient = amazonSimpleEmailService;
            _sesSettings = options.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(IEvent processedFileEvent, CancellationToken stoppingToken)
        {
            var @event = processedFileEvent as ProcessedFileEvent;
            if (@event == null)
            {
                throw new ArgumentException("Invalid event type", nameof(processedFileEvent));
            }

            _logger.LogInformation($"Preparing to send email for file {@event.FileName} to {@event.UserMail}.");
            var sendRequest = new Amazon.SimpleEmail.Model.SendEmailRequest
            {
                Source = _sesSettings.SenderEmail,
                Destination = new Amazon.SimpleEmail.Model.Destination
                {
                    ToAddresses = new List<string> { _sesSettings.RecipientEmail, @event.UserMail }
                },
                Message = new Amazon.SimpleEmail.Model.Message
                {
                    Subject = new Amazon.SimpleEmail.Model.Content("Notification"),
                    Body = new Amazon.SimpleEmail.Model.Body
                    {
                        Text = new Amazon.SimpleEmail.Model.Content($"The file {@event.FileName} has been processed successfully.")
                    }
                }
            };

            _logger.LogInformation($"Sending email to {@event.UserMail} for file {@event.FileName}.");
            await _sesClient.SendEmailAsync(sendRequest, stoppingToken);

            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                EventType = processedFileEvent.GetType().Name,
                UserMail = @event.UserMail,
                SentIt = true,
                CreatedAt = DateTime.UtcNow
            };
            
            _logger.LogInformation($"Creating notification record for {@event.UserMail}.");
            base.Create(notification);
        }

        public IEnumerable<Notification> GetPaginated(int page, int pageSize)
        {
            return base.GetPaginated(page, pageSize);
        }
    }
}
