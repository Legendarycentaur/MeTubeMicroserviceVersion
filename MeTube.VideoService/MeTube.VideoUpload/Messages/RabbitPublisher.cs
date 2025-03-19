using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RabbitMQ.Client;

public class RabbitPublisher: IRabbitMqPublisher
{
    private readonly ConnectionFactory _factory;

    public RabbitPublisher()
    {
        
        _factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
    }

    public async Task PublishVideoDeletion(string videoFilename, string imageFilename)
    {
    using var connection = await _factory.CreateConnectionAsync();
    using var channel = await connection.CreateChannelAsync();

    string routingKey = "delete_videos"; 
    string queueName = $"{routingKey}_queue"; 

    // Declare queue (same as UserService)
    await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false);

    var message = new { VideoFilename = videoFilename, ImageFilename = imageFilename };
    string jsonMessage = JsonSerializer.Serialize(message);
    var body = Encoding.UTF8.GetBytes(jsonMessage);

    // ✅ Use the correct exchange name ("logs")
    await channel.BasicPublishAsync(exchange: "logs", routingKey: routingKey, body: body);

    Console.WriteLine($"[RabbitMQ] Sent deletion request for Video: {videoFilename}, Image: {imageFilename}");
    }

}
