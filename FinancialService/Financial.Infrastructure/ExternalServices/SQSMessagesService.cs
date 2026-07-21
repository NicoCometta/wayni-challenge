using Amazon.SQS;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Domain.Events;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSMessagesService : IEventsPublisher
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly IOptions<AwsSQSConfig> _configurations;

        public SQSMessagesService(IAmazonSQS sqsClient, IOptions<AwsSQSConfig> configurations)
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
