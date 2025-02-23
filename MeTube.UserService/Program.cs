using MeTube.UserService;
using MeTube.UserService.Data;
using MeTube.UserService.Messages;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Configuration.AddEnvironmentVariables();
// var connectionString = Environment.GetEnvironmentVariable("DefaultConnection") 
//                        ?? builder.Configuration["DefaultConnection"];
// var conn = builder.Configuration["Test"];
// System.Console.WriteLine( $"sdasd: {conn}");
// Console.WriteLine($"Connection string from configuration new: {connectionString}"); // Log the connection string
// if (string.IsNullOrEmpty(connectionString))
// {
//     Console.WriteLine("Connection string is null or empty!!!!"); // Add this for debugging
// }
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer("Server=host.docker.internal,1433;Database=MeTubeDB;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;");
});
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSingleton<RabbitPublisher>();

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5000); // Listen on port 5000 on all network interfaces
});


var app = builder.Build();
app.MapControllers();
var consumer = new RabbitReciever();
await consumer.GetRecieverAsync();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.Run();
