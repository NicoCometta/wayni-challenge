using Amazon.SQS;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using FilesManager.Application.Services.Events;
using FilesManager.Domain.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FilesManager.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly ILogger<SQSMessagesService> _logger;
        private readonly IConfiguration _configuration;

        public SQSMessagesService(IAmazonSQS sqsClient,
            ILogger<SQSMessagesService> logger,
            IConfiguration configuration)
        {
            _sqsClient = sqsClient;
            _logger = logger;
            _configuration = configuration;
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
                    MessageBody = eventData,
                    MessageAttributes = new Dictionary<string, Amazon.SQS.Model.MessageAttributeValue>
                    {
                        { "EventType", new Amazon.SQS.Model.MessageAttributeValue { DataType = "String", StringValue = @event.GetType().Name } }
                    }
                };

                var response = await _sqsClient.SendMessageAsync(sendMessageRequest);
                if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
                {
                    throw new InvalidOperationException($"Failed to send message to SQS: {response.HttpStatusCode}");
                }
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
                queueName = _configuration[EnvironmentVariables.SqsQueueFileUploaded];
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
