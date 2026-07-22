using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notifications.Application.Adapters;
using Notifications.Application.Adapters.Configs;
using Notifications.Application.Services;
using Notifications.Application.Services.Events;
using Notifications.Domain.Services;

namespace Notifications.Infrastructure.ExternalServices
{
    public class SQSEventsListener : BackgroundService, IEventsListener
    {
        private readonly ILogger<SQSEventsListener> _logger;
        private readonly IAmazonSQS _sqsClient;
        private readonly IOptions<AwsSQSConfig> _sqsSettings;
        private readonly IServiceScopeFactory _scopeFactory;

        public SQSEventsListener(IAmazonSQS amazonSQS, IOptions<AwsSQSConfig> options,
            IServiceScopeFactory scopeFactory,
            ILogger<SQSEventsListener> logger)
        {
            _sqsClient = amazonSQS;
            _sqsSettings = options;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var queueUrl = _sqsSettings.Value.QueueUrl;
                    var receiveMessageRequest = new Amazon.SQS.Model.ReceiveMessageRequest
                    {
                        QueueUrl = queueUrl,
                        MaxNumberOfMessages = 10,
                        WaitTimeSeconds = 20
                    };
                    var receiveMessageResponse = _sqsClient.ReceiveMessageAsync(receiveMessageRequest, stoppingToken).Result;
                    foreach (var message in receiveMessageResponse.Messages)
                    {
                        await ProcessMessageAsync(message, stoppingToken);

                        // Delete the message from the queue after processing
                        var deleteMessageRequest = new Amazon.SQS.Model.DeleteMessageRequest
                        {
                            QueueUrl = queueUrl,
                            ReceiptHandle = message.ReceiptHandle
                        };
                        _sqsClient.DeleteMessageAsync(deleteMessageRequest, stoppingToken).Wait();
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
    }
}
