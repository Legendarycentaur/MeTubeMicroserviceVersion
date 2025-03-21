using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using MeTube.UserService.Data;
using MeTube.VideoUpload.Controllers;
using Microsoft.EntityFrameworkCore.SqlServer;
using MeTube.VideoUpload.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MeTube.VideoUpload.Services.IServices;
using Metube.videoService.MeTube.VideoUpload.Services;





namespace MeTube.VideoUpload;

public class Program
{
    [RequiresUnreferencedCode("Calls AddControllers which requires unreferenced code.")]
    public static void Main(string[] args)
    {
        // Environment.SetEnvironmentVariable("DOTNET_SYSTEM_GLOBALIZATION_INVARIANT", "false");
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddOpenApi();
        var connectionString = Environment.GetEnvironmentVariable("DefaultConnection_VIDEO") 
        ?? builder.Configuration.GetConnectionString("DefaultConnection_VIDEO");
        Console.WriteLine("Connection string: " + connectionString);
        builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Limits.MaxRequestBodySize = long.MaxValue;
        });

        builder.Services.AddHttpClient("API", options => { options.BaseAddress = new Uri(Environment.GetEnvironmentVariable("AZURE_API") ?? "http://host.docker.internal:5000/api/"); options.Timeout = TimeSpan.FromMinutes(2); options.MaxResponseContentBufferSize = int.MaxValue; });

        builder.Services.AddScoped<IUploadService, UploadService>();
        builder.Services.AddScoped<IStreamingService, StreamingService>();

        builder.Services.AddScoped<ILikedUserService, LikedUsersService>();

        builder.Configuration.AddEnvironmentVariables();

        builder.Services.AddAutoMapper(typeof(Program));
        // RABBIT
        builder.Services.AddSingleton<IRabbitMqPublisher, RabbitPublisher>();
        builder.Services.AddSingleton<RabbitReceiver>();
        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var receiver1 = scope.ServiceProvider.GetRequiredService<RabbitReceiver>();
            _ = receiver1.GetReceiverAsync();
        }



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

        var receiver = app.Services.GetRequiredService<RabbitReceiver>();
        Task.Run(() => receiver.GetReceiverAsync());
        
        // app.UseHttpsRedirection();
        app.MapControllers();

        string VIDEOSERVICE_PORT = Environment.GetEnvironmentVariable("VIDEOSERVICE_PORT") ?? "5001";
        Console.WriteLine($"VideoService online and listening on port {VIDEOSERVICE_PORT}.");
        app.Run($"http://*:{VIDEOSERVICE_PORT}");
    }
}




