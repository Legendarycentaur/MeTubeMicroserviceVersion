using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using MeTube.UserService.Data;
using MeTube.VideoUpload.Controllers;
using Microsoft.EntityFrameworkCore.SqlServer;
using MeTube.VideoUpload.Services;
using Microsoft.EntityFrameworkCore;

namespace MeTube.VideoUpload;

public class Program
{
    [RequiresUnreferencedCode("Calls AddControllers which requires unreferenced code.")]
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // var connectionString = Environment.GetEnvironmentVariable("DefaultConnection");
        // if(connectionString is null)
        // {
           var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        // }

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
        });

        builder.Services.AddControllers();
        builder.Services.AddScoped<UploadService>();
        var app = builder.Build();

        app.MapControllers();
        app.Run();
    }
}




