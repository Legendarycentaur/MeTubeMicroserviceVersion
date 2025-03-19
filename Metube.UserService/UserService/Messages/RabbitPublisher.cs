using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace UserService.Messages;

public class RabbitPublisher
{
    private readonly ConnectionFactory _factory;

    public RabbitPublisher()
    {


        _factory = new ConnectionFactory()
        {
            HostName = "rabbitmq", // Change this if RabbitMQ is running on a different host
            Port = 5672, // RabbitMQ AMQP port
            UserName = "guest",
            Password = "guest"
        };
    }
    public async Task PublishMessage<T>(string routingKey, T message)
    {
        // create connection and channel
        using (var connection = await _factory.CreateConnectionAsync())
        using (var channel = await connection.CreateChannelAsync())
        {

            string queueName = $"deleted_users_queue";
            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
            // create a queue
            await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false);
            await channel.QueueBindAsync(queue: queueName, exchange: "logs", routingKey: "");
            string jsonMessage = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(jsonMessage);
            // publish to queue
            await channel.BasicPublishAsync(exchange: "logs", routingKey: string.Empty, body: body);
            Console.WriteLine($"Sent: {message}");
        }
    }
}
