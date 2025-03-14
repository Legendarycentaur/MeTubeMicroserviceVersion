using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MeTube.VideoUpload.Messages;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class RabbitReceiver
{
    private readonly ConnectionFactory _factory;

    public RabbitReceiver()
    {
        _factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
    }

    public async Task GetReceiverAsync()
    {
        var connection = await _factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        string queueName = "deleted_users_queue";

        // Declare the queue
        await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            // Deserialize message (assuming it's a JSON object containing an ID)
            var userDeletedMessage = JsonSerializer.Deserialize<UserDeletedMessage>(message);
            Console.WriteLine($"Received deleted user message: {userDeletedMessage.Id}");

            // Simulate async work
            await Task.Delay(500);

            // Here, you can add logic to delete videos belonging to this user.
        };

        await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);

        // Keep the consumer running
        await Task.Delay(-1);
    }
}
