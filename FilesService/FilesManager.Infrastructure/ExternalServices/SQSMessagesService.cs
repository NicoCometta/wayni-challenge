using Amazon.SQS;
using FilesManager.Application.Adapters;
using FilesManager.Application.Adapters.Configs;
using FilesManager.Domain.Events;
using Microsoft.Extensions.Options;

namespace FilesManager.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly IOptions<AwsSQSService> _configurations;

        public SQSMessagesService(IAmazonSQS sqsClient, IOptions<AwsSQSService> configurations)
        {
            _sqsClient = sqsClient;
            _configurations = configurations;
        }

        public Task PublishAsync(IEvent @event)
        {
            var eventData = System.Text.Json.JsonSerializer.Serialize(@event);

            var sendMessageRequest = new Amazon.SQS.Model.SendMessageRequest
            {
                QueueUrl = _configurations.Value.QueueUrl,
                MessageBody = eventData
            };
            
            return _sqsClient.SendMessageAsync(sendMessageRequest);
        }
    }
}
