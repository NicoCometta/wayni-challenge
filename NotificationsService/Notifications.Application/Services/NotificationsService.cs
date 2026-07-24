using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notifications.Application.Adapters.Configs;
using Notifications.Application.DTOs;
using Notifications.Application.Services.Events;
using Notifications.Domain.DTOs;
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
            var response = await _sesClient.SendEmailAsync(sendRequest, stoppingToken);

            var sentIt = response != null && response.HttpStatusCode == System.Net.HttpStatusCode.OK;

            SaveNotification(response, sentIt, @event.UserMail, processedFileEvent.GetType().Name);
        }

        public IEnumerable<IDto> GetPaginated(int page, int pageSize)
        {
            return base.GetPaginated(page, pageSize).Select(n => new NotificationResponse(n));
        }

        private void SaveNotification(SendEmailResponse? response, bool sentIt, string userMail, string eventType)
        {
            _logger.LogInformation($"Creating notification record for {userMail}.");
            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                EventType = eventType,
                UserMail = userMail,
                SentIt = sentIt,
                CreatedAt = DateTime.UtcNow
            };

            base.Create(notification);
        }

    }
}
