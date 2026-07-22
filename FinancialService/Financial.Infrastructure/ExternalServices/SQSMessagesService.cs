using Amazon.SQS;
using Amazon.SQS.Model;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Application.Services.Events;
using Financial.Domain.Events;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly AwsSQSConfig _awsSQSConfig;

        public SQSMessagesService(IAmazonSQS sqsClient, IOptions<AwsSQSConfig> configurations)
        {
            _sqsClient = sqsClient;
            _awsSQSConfig = configurations.Value;
        }

        public async Task PublishAsync(IEvent @event)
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

        private async Task<string> GetQueueUrlAsync(IEvent @event)
        {
            var queueName = @event switch
            {
                FileUploadedEvent => _awsSQSConfig.UploadedQueueName,
                ProcessedFileEvent => _awsSQSConfig.ProcessedQueueName,
                _ => throw new ArgumentException($"Unsupported event type: {@event.GetType().Name}")
            };

            var response = await _sqsClient.GetQueueUrlAsync(queueName);
            return response.QueueUrl;
        }
    }
}
