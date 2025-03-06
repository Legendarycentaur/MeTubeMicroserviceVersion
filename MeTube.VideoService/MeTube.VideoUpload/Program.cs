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
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ?? builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<ApplicationDbContext>(options=> options.UseSqlServer(connectionString));

        builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
        });

        builder.Services.AddHttpClient();

        builder.Services.AddScoped<IUploadService,UploadService>();
        builder.Services.AddAutoMapper(typeof(Program));
        
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.Migrate(); // Apply migrations          
        }
        // app.UseHttpsRedirection();
        app.MapControllers();

        int? VIDEOSERVICE_PORT = app.Configuration.GetValue<int?>("VIDEOSERVICE_PORT") ?? 5001;
        Console.WriteLine($"VideoService online and listening on port {(int)VIDEOSERVICE_PORT}.");
        app.Run($"http://*:{(int)VIDEOSERVICE_PORT}");
    }
}




