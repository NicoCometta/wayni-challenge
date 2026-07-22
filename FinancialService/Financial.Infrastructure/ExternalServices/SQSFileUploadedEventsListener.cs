using Amazon.SQS;
using Amazon.SQS.Model;
using Financial.Application.Adapters;
using Financial.Application.Adapters.Configs;
using Financial.Application.Services.Events;
using Financial.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSFileUploadedEventsListener : BackgroundService, IEventsListener
    {
        private readonly ILogger<SQSFileUploadedEventsListener> _logger;
        private readonly IAmazonSQS _sqsClient;
        private readonly AwsSQSConfig _awsSQSConfig;
        private readonly IServiceScopeFactory _scopeFactory;

        public SQSFileUploadedEventsListener(IAmazonSQS amazonSQS, IOptions<AwsSQSConfig> options, IServiceScopeFactory scopeFactory, ILogger<SQSFileUploadedEventsListener> logger)
        {
            _sqsClient = amazonSQS;
            _awsSQSConfig = options.Value;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var queueUrl = await GetQueueUrlAsync();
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

                using (var scope = _scopeFactory.CreateScope())
                {
                    var debtorService = scope.ServiceProvider.GetRequiredService<IDebtorService>();

                    await debtorService.ProcessFileUploadedEventAsync(fileUploadedEvent, stoppingToken);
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
            var response = await _sqsClient.GetQueueUrlAsync(_awsSQSConfig.UploadedQueueName);
            return response.QueueUrl;
        }
    }
}
