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
        using (var connection = await _factory.CreateConnectionAsync())
        using (var channel = await connection.CreateChannelAsync())
        {
            //string queueName = $"delete_videos_queue";
            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
            
            var message = new { VideoFilename = videoFilename, ImageFilename = imageFilename };

            // create a queue
            //await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false);
            //await channel.QueueBindAsync(queue: queueName, exchange: "logs", routingKey: "");
            string jsonMessage = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(jsonMessage);

            // publish queue
            await channel.BasicPublishAsync(exchange: "logs", routingKey: string.Empty, body: body);
            Console.WriteLine($"[RabbitMQ] Sent deletion request for Video: {videoFilename}, Image: {imageFilename}");
        }
    }
}
