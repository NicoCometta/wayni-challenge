using Amazon.SQS;
using Amazon.SQS.Model;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Application.Services.Events;
using Financial.Domain.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSEventsListener : BackgroundService, IEventsListener
    {
        private readonly ILogger<SQSEventsListener> _logger;
        private readonly IAmazonSQS _sqsClient;
        private readonly IOptions<AwsSQSConfig> _sqsSettings;
        private readonly IDebtorService _debtorService;

        public SQSEventsListener(IAmazonSQS amazonSQS, IOptions<AwsSQSConfig> options, IDebtorService debtorService, ILogger<SQSEventsListener> logger)
        {
            _sqsClient = amazonSQS;
            _sqsSettings = options;
            _debtorService = debtorService;
            _logger = logger;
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
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // Wait before retrying
                }
            }
        }

        private async Task ProcessMessageAsync(Message message, CancellationToken stoppingToken)
        {
            _logger.LogInformation($"Received message: {message.Body}");
            try
            {
                var fileUploadedEvent = System.Text.Json.JsonSerializer.Deserialize<FileUploadedEvent>(message.Body);
                
                if (fileUploadedEvent == null)
                {
                    _logger.LogWarning($"Failed to deserialize message: {message.MessageId}");
                    return;
                }

                await _debtorService.ProcessFileUploadedEventAsync(fileUploadedEvent, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing message: {message.MessageId}");
                throw;
            }
        }
    }
}
