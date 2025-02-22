using MeTube.UserService;
using MeTube.UserService.Data;
using MeTube.UserService.Messages;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSingleton<RabbitPublisher>();

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5000); // Listen on port 5000 on all network interfaces
});
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default");
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(connectionString));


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
