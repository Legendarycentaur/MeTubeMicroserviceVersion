using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using MeTube.VideoUpload.Controllers;
using MeTube.VideoUpload.Services;

namespace MeTube.VideoUpload;

public class Program
{
    [RequiresUnreferencedCode("Calls AddControllers which requires unreferenced code.")]
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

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




