using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Notifications.Application.Adapters;
using Notifications.Application.Adapters.Configs;
using Notifications.Application.Services.Events;
using Notifications.Domain.Services;

namespace Notifications.Infrastructure.ExternalServices
{
    public class SQSEventsListener : BackgroundService, IEventsListener
    {
        private readonly ILogger<SQSEventsListener> _logger;
        private readonly IAmazonSQS _sqsClient;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;

        public SQSEventsListener(IAmazonSQS amazonSQS,
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<SQSEventsListener> logger)
        {
            _sqsClient = amazonSQS;
            _logger = logger;
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var queueUrl = await GetQueueUrlAsync();
                    var receiveMessageResponse = await ReceiveMessageAsync(queueUrl, stoppingToken);

                    if (ThereAreMessageToProcess(receiveMessageResponse))
                    {
                        foreach (var message in receiveMessageResponse.Messages)
                        {
                            await ProcessMessageAsync(message, stoppingToken);

                            await DeleteMessageAsync(queueUrl, message, stoppingToken);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while processing SQS messages.");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }

        private async Task ProcessMessageAsync(Message message, CancellationToken stoppingToken)
        {
            _logger.LogInformation($"Received message: {message.Body}");
            try
            {
                var processedFileEvent = System.Text.Json.JsonSerializer.Deserialize<ProcessedFileEvent>(message.Body);
                
                if (processedFileEvent == null)
                {
                    _logger.LogWarning($"Failed to deserialize message: {message.MessageId}");
                    return;
                }

                using (var scope = _scopeFactory.CreateScope())
                {
                    var notificationsService = scope.ServiceProvider.GetRequiredService<INotificationsService>();

                    await notificationsService.SendEmailAsync(processedFileEvent, stoppingToken);
                }
                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing message: {message.MessageId}");
                throw;
            }
        }

        private async Task<string> GetQueueUrlAsync()
        {
            var queueName = _configuration[EnvironmentVariables.SqsQueueFileProcessed];

            if (queueName == null || queueName.Trim() == string.Empty)
            {
                throw new ArgumentException("The processed queue name is null or empty.");
            }

            _logger.LogInformation($"Retrieving SQS queue URL for queue: {_configuration[EnvironmentVariables.SqsQueueFileProcessed]}");
            var response = await _sqsClient.GetQueueUrlAsync(queueName);
            _logger.LogInformation($"Retrieved SQS queue URL: {response.QueueUrl}");
            return response.QueueUrl;
        }

        private async Task<ReceiveMessageResponse> ReceiveMessageAsync(string queueUrl, CancellationToken stoppingToken)
        {
            var receiveMessageRequest = new Amazon.SQS.Model.ReceiveMessageRequest
            {
                QueueUrl = queueUrl,
                MaxNumberOfMessages = 10,
                WaitTimeSeconds = 20
            };

            return await _sqsClient.ReceiveMessageAsync(receiveMessageRequest, stoppingToken).ConfigureAwait(false);
        }

        private async Task DeleteMessageAsync(string queueUrl, Message message, CancellationToken stoppingToken)
        {
            var deleteMessageRequest = new Amazon.SQS.Model.DeleteMessageRequest
            {
                QueueUrl = queueUrl,
                ReceiptHandle = message.ReceiptHandle
            };

            await _sqsClient.DeleteMessageAsync(deleteMessageRequest, stoppingToken).ConfigureAwait(false);
        }

        private bool ThereAreMessageToProcess(ReceiveMessageResponse receiveMessageResponse)
        {
            return receiveMessageResponse.HttpStatusCode == System.Net.HttpStatusCode.OK
                && receiveMessageResponse.Messages != null
                && receiveMessageResponse.Messages.Any();
        }

    }
}
