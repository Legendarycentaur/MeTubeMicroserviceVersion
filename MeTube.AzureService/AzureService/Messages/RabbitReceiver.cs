using System.Text;
using System.Text.Json;
using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AzureService.Messages
{
    public class RabbitReceiver : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ConnectionFactory _factory;
        private readonly string _queueName = "delete_videos_queue"; // Ensure this matches the publisher

        public RabbitReceiver(IServiceScopeFactory scopeFactory, BlobServiceClient blobServiceClient)
        {
            _scopeFactory = scopeFactory;
            _blobServiceClient = blobServiceClient;

            _factory = new ConnectionFactory()
            {
                HostName = "rabbitmq", // Use the correct hostname from your Docker network
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: _queueName, durable: false, exclusive: false, autoDelete: false);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var videoMessage = JsonSerializer.Deserialize<DeleteVideoMessage>(message);
                    if (videoMessage != null)
                    {
                        await DeleteVideoFromAzure(videoMessage.VideoPath, videoMessage.ImagePath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RabbitMQ] Error processing message: {ex.Message}");
                }

                await channel.BasicAckAsync(ea.DeliveryTag, false);
            };

            await channel.BasicConsumeAsync(queue: _queueName, autoAck: false, consumer: consumer);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task DeleteVideoFromAzure(string videoPath, string imagePath)
        {
            try
            {
                string videoContainer = "videoblobs"; // Ensure this is the correct container name
                string imageContainer = "imageblobs"; // Ensure this is the correct container name

                var videoContainerClient = _blobServiceClient.GetBlobContainerClient(videoContainer);
                var imageContainerClient = _blobServiceClient.GetBlobContainerClient(imageContainer);

                // Delete video
                var videoBlobClient = videoContainerClient.GetBlobClient(videoPath);
                await videoBlobClient.DeleteIfExistsAsync();
                Console.WriteLine($"[AzureService] Deleted video: {videoPath}");

                // Delete image
                var imageBlobClient = imageContainerClient.GetBlobClient(imagePath);
                await imageBlobClient.DeleteIfExistsAsync();
                Console.WriteLine($"[AzureService] Deleted image: {imagePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AzureService] Error deleting files: {ex.Message}");
            }
        }
    }

    public class DeleteVideoMessage
    {
        public string VideoPath { get; set; }
        public string ImagePath { get; set; }
    }
}
