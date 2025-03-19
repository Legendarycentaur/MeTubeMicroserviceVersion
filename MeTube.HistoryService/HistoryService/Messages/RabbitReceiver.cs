using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using HistoryService.Data;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class RabbitReceiver
{
    private readonly ConnectionFactory _factory;
    private readonly IServiceScopeFactory _scopeFactory;

    public RabbitReceiver(IServiceScopeFactory scopeFactory)
    {
        
        _factory = new ConnectionFactory()
        {
            HostName = "rabbitmq",
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };
        _scopeFactory = scopeFactory;
    }

    public async Task GetReceiverAsync()
    {
        var connection = await _factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();

        string queueName = "deleted_users_queue";

        // Declare queue

        await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
        await channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);
        await channel.QueueBindAsync(queue: queueName, exchange: "logs", routingKey: "");

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            var userDeletedMessage = JsonSerializer.Deserialize<UserDeletedMessage>(message);
            Console.WriteLine($"[HistoryService] Received deleted user message: {userDeletedMessage.Id}");

            await DeleteHistoryForUser(userDeletedMessage.Id);
        };

        await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);

        await Task.Delay(-1);
    }

    private async Task DeleteHistoryForUser(int userId)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();

        var userHistory = await dbContext.Histories.Where(h => h.UserId == userId).ToListAsync();
        if (!userHistory.Any())
        {
            Console.WriteLine($"[RabbitMQ] No history found for user {userId}");
            return;
        }

        dbContext.Histories.RemoveRange(userHistory);
        await dbContext.SaveChangesAsync();

        Console.WriteLine($"[RabbitMQ] Deleted all history for user {userId}");
    }
}
