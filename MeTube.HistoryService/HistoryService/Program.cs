using Microsoft.EntityFrameworkCore;
using HistoryService.Data;
using MeTube.HistoryService.Profiles;

var builder = WebApplication.CreateBuilder(args);

// Get connection string from environment variable or appsettings.json
var connectionString = Environment.GetEnvironmentVariable("DefaultConnection")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Connection string: {connectionString}");

builder.Services.AddDbContext<HistoryDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5005); // Ensure the service listens on the correct port
});




// Add controllers and AutoMapper
builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Add CORS so other services can call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// RABBIT
builder.Services.AddSingleton<RabbitReceiver>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var receiver = scope.ServiceProvider.GetRequiredService<RabbitReceiver>();
    _ = receiver.GetReceiverAsync();
}

// Run database migrations at startup (if needed)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HistoryDbContext>();
    
  

    int maxRetries = 5;
    int retryCount = 0;
    while (retryCount < maxRetries)
    {
        try
        {
            Task.Delay(4000).Wait();
            dbContext.Database.Migrate(); // Apply migrations  
            break;
        }
        catch (Exception)
        {
            retryCount++;
        }
    }
}


app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
