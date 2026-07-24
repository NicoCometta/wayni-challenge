using Amazon.SQS;
using Amazon.SQS.Model;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Application.Services.Events;
using Financial.Domain.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly IConfiguration _configurations;

        public SQSMessagesService(IAmazonSQS sqsClient, IConfiguration configurations)
        {
            _sqsClient = sqsClient;
            _configurations = configurations;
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
                FileUploadedEvent => _configurations[EnvironmentVariables.SqsQueueFileUploaded],
                ProcessedFileEvent => _configurations[EnvironmentVariables.SqsQueueFileProcessed],
                _ => throw new ArgumentException($"Unsupported event type: {@event.GetType().Name}")
            };

            var response = await _sqsClient.GetQueueUrlAsync(queueName);
            if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception($"Failed to get queue URL for {queueName}. Status code: {response.HttpStatusCode}");
            }

            return response.QueueUrl;
        }
    }
}
