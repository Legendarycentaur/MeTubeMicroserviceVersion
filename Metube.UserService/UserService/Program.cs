using UserService;
using UserService.Data;
using UserService.Messages;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
var connectionString = Environment.GetEnvironmentVariable("DefaultConnection") 
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddSingleton<RabbitPublisher>();

var app = builder.Build();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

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
// RABBIT

await Task.Run(async () =>
{
    var consumer = new RabbitReciever();
    await consumer.GetRecieverAsync();
}); // BEHÖVS DENNA MED TANKE PÅ ATT DET BARA FINNS EN PUBLISHER CLASS HÄR?

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

int user_port = app.Configuration.GetValue<int>("User_Port");
app.Run($"http://0.0.0.0:{user_port}");
