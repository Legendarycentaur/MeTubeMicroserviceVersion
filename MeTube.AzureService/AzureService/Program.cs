using Azure.Storage.Blobs;
using Microsoft.Extensions.Azure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
var connection = Environment.GetEnvironmentVariable("BLOBSTORAGE");
System.Console.WriteLine("Connection String:" + connection);
builder.Services.AddAzureClients(clientBuilder =>
            {
                clientBuilder.AddBlobServiceClient(Environment.GetEnvironmentVariable("BLOBSTORAGE") ?? throw new Exception("BlobConnectionstring Not found")); // will change to env variable
            });
            
builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.MapControllers();

string port = Environment.GetEnvironmentVariable("AZURESERVICE_PORT") ?? "5003";
Console.WriteLine("Port: " + port);
app.Run($"http://*:{port}");

