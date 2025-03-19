using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database connection
var connectionString = Environment.GetEnvironmentVariable("DefaultConnection");
System.Console.WriteLine("Connection string: " + connectionString);
builder.Services.AddDbContext<CommentsDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// Repositories
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
// RABBIT
builder.Services.AddSingleton<RabbitReceiver>();
using (var scope = app.Services.CreateScope())
{
    var receiver1 = scope.ServiceProvider.GetRequiredService<RabbitReceiver>();
    _ = receiver1.GetReceiverAsync();
}

app.UseAuthorization();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CommentsDbContext>();
    int maxRetries = 5;
    int retryCount = 0;
    while (retryCount < maxRetries)
    {
        try
        {
            Task.Delay(4000).Wait();
            db.Database.Migrate(); // Apply migrations  
            break;
        }
        catch (Exception)
        {
            retryCount++;
        }
    }
}
string COMMENTSSERVICE_PORT = Environment.GetEnvironmentVariable("COMMENTSSERVICE_PORT") ?? "5005";
app.Run($"http://*:{COMMENTSSERVICE_PORT}");