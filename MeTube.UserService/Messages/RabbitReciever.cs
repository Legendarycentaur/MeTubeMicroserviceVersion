using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
namespace MeTube.UserService;

public class RabbitReciever
{
    public RabbitReciever()
    {
        _ = GetRecieverAsync();
    }

    public async Task GetRecieverAsync()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        string queueName = "deleted_users_queue";

        await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            Console.WriteLine($"Received: {message}");
        };
        await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);

    }
}
