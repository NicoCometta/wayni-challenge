using Amazon.SQS;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using FilesManager.Application.Services.Events;
using FilesManager.Domain.Events;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FilesManager.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly AwsSQSConfig _awsSQSConfig;
        private readonly ILogger<SQSMessagesService> _logger;

        public SQSMessagesService(IAmazonSQS sqsClient, IOptions<AwsSQSConfig> awsSQSConfig, ILogger<SQSMessagesService> logger)
        {
            _sqsClient = sqsClient;
            _awsSQSConfig = awsSQSConfig.Value;
            _logger = logger;
        }

        public async Task PublishAsync(IEvent @event)
        {
            try
            {
                var eventData = System.Text.Json.JsonSerializer.Serialize(@event);
                var queueUrl = await GetQueueUrlAsync(@event);

                var sendMessageRequest = new Amazon.SQS.Model.SendMessageRequest
                {
                    QueueUrl = queueUrl,
                    MessageBody = eventData
                };

                await _sqsClient.SendMessageAsync(sendMessageRequest);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error publishing event to SQS: {@event.GetType().Name}");
                throw;
            }
        }

        private async Task<string> GetQueueUrlAsync(IEvent @event)
        {

            var queueName = string.Empty;
            if (@event is FileUploadedEvent)
            {
                queueName = _awsSQSConfig.UploadedQueueName;
            }
            else
            {
                throw new ArgumentException($"Unsupported event type: {@event.GetType().Name}");
            }

            var response = await _sqsClient.GetQueueUrlAsync(queueName);
            return response.QueueUrl;
        }
    }
}
