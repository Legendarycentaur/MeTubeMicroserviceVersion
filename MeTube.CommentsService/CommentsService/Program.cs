using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database connection
builder.Services.AddDbContext<CommentsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<ICommentRepository, CommentRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();
string WEBPAGE_PORT = Environment.GetEnvironmentVariable("COMMENTSSERVICE_PORT") ?? "5005";
Console.WriteLine($"VideoService online and listening on port {WEBPAGE_PORT}.");
app.Run($"http://*:{COMMENTSSERVICE_PORT}");