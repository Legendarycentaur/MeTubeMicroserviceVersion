using System.Text;
using System.Text.Json;
using MeTube.CommentsService.Messages;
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
                Console.WriteLine($"[CommentsService] Received deleting comments for user message {userDeletedMessage.Id}");

                await DeleteCommentsForUser(userDeletedMessage.Id);
            };

            await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);
            await Task.Delay(-1);
        }

        private async Task DeleteCommentsForUser(int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<CommentsDbContext>();

            var userComments = await dbContext.Comments.Where(c => c.UserId == userId).ToListAsync();
            if (userComments.Any())
            {
                dbContext.Comments.RemoveRange(userComments);
                await dbContext.SaveChangesAsync();
                Console.WriteLine($"[RabbitMQ] Deleted all comments for user {userId}");
            }
        }
    }

