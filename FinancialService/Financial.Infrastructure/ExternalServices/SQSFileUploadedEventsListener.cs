using Amazon.SQS;
using Amazon.SQS.Model;
using Financial.Application.Adapters;
using Financial.Application.Services.Events;
using Financial.Domain.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Financial.Infrastructure.ExternalServices
{
    public class SQSFileUploadedEventsListener : BackgroundService, IEventsListener
    {
        private readonly ILogger<SQSFileUploadedEventsListener> _logger;
        private readonly IAmazonSQS _sqsClient;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;

        public SQSFileUploadedEventsListener(IAmazonSQS amazonSQS,
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory, 
            ILogger<SQSFileUploadedEventsListener> logger)
        {
            _sqsClient = amazonSQS;
            _configuration = configuration;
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
                    var receiveMessageResponse = await ReceiveMessageAsync(queueUrl, stoppingToken);
                    if (ThereAreMessageToProcess(receiveMessageResponse))
                    {
                        foreach (var message in receiveMessageResponse.Messages)
                        {
                            await ProcessMessageAsync(message, stoppingToken);

                            await DeleteMessageAsync(message, queueUrl, stoppingToken);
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

        private async Task<ReceiveMessageResponse> ReceiveMessageAsync(string queueUrl, CancellationToken stoppingToken)
        {
            var receiveMessageRequest = new Amazon.SQS.Model.ReceiveMessageRequest
            {
                QueueUrl = queueUrl,
                MaxNumberOfMessages = 10,
                WaitTimeSeconds = 20
            };

            return await _sqsClient.ReceiveMessageAsync(receiveMessageRequest, stoppingToken);
        }

        private async Task<string> GetQueueUrlAsync()
        {
            var response = await _sqsClient.GetQueueUrlAsync(_configuration["SQS_QUEUE_FILE_UPLOADED"]);
            return response.QueueUrl;
        }

        private async Task DeleteMessageAsync(Message message, string queueUrl, CancellationToken stoppingToken)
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
