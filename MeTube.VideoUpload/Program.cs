using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace MeTube.VideoUpload;

public class Program
{
    [RequiresUnreferencedCode("Calls AddControllers which requires unreferenced code.")]
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();

        var app = builder.Build();

        app.MapControllers();
        app.Run();
    }
}




