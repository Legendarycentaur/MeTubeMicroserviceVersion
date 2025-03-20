using System.Text;
using System.Text.Json;
using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace AzureService.Messages
{
    public class RabbitReceiver
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ConnectionFactory _factory; 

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

        public async Task GetReceiverAsync()
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            string queueName = "azure_queue";


            // Declare queue
            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
            await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
            await channel.QueueBindAsync(queue: queueName, exchange: "logs", routingKey: "");

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    Console.WriteLine($"[RabbitMQ] Received raw message: {message}");
                    var videoMessage = JsonSerializer.Deserialize<DeleteVideoMessage>(message);
                    
                    if (videoMessage != null)
                    {
                        Console.WriteLine($"[RabbitMQ] Deserialized message: VideoPath={videoMessage.VideoFilename}, ImagePath={videoMessage.ImageFilename}"); 
                                                      
                        await DeleteFilesFromAzure(videoMessage.VideoFilename, videoMessage.ImageFilename);                       
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[RabbitMQ] Error processing message: {ex.Message}");
                }

                //await channel.BasicAckAsync(ea.DeliveryTag, false);
            };

            await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);
            await Task.Delay(-1); 
        }

        

        private async Task DeleteFilesFromAzure(string videoPath, string imagePath)
        {
            try
            {
                string videoContainer = "videoblobs"; 
                string imageContainer = "imageblobs"; 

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
        public string VideoFilename { get; set; }
        public string ImageFilename { get; set; }
    }
}
