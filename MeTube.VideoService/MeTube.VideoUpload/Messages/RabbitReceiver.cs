using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MeTube.UserService.Data;
using MeTube.VideoUpload.Messages;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public class RabbitReceiver
{
    private readonly ConnectionFactory _factory;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IRabbitMqPublisher _rabbitMqPublisher;

    public RabbitReceiver(IServiceScopeFactory scopeFactory, IRabbitMqPublisher rabbitMqPublisher)
    {
        _rabbitMqPublisher = rabbitMqPublisher;
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        
        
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
            Console.WriteLine($"Received deleted user message: {userDeletedMessage.Id}");

            await DeleteVideosForUser(userDeletedMessage.Id);
        };

        await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);

        // Keep the consumer running
        await Task.Delay(-1);
    }

    

    private async Task DeleteVideosForUser(int userId)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var userLikes = await dbContext.Likes.Where(l => l.UserId == userId).ToListAsync();
        var userVideos = await dbContext.Videos.Where(v => v.UserId == userId).ToListAsync(); 

        if (!userVideos.Any())
        {
            Console.WriteLine($"[RabbitMQ] No videos found for user {userId}");
            return;
        }

        foreach (var video in userVideos)
        {
            // Publish message to AzureService to delete video and thumbnail
            await _rabbitMqPublisher.PublishVideoDeletion(video.VideoPath, video.ImagePath);
        }

        if (userLikes.Any())
        {
            dbContext.Likes.RemoveRange(userLikes); //Toggle?
        }
       
        dbContext.Videos.RemoveRange(userVideos);
        await dbContext.SaveChangesAsync();

        Console.WriteLine($"[RabbitMQ] Deleted all videos for user {userId}");
    }
}
