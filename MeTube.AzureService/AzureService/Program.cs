using Azure.Storage.Blobs;
using AzureService.Messages;
using Microsoft.Extensions.Azure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddAzureClients(clientBuilder =>
            {
                clientBuilder.AddBlobServiceClient(Environment.GetEnvironmentVariable("BLOBSTORAGE") ?? throw new Exception("BlobConnectionstring Not found")); // will change to env variable
            });
            
builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
});

builder.Services.AddSingleton<RabbitReceiver>();
var app = builder.Build();


// RABBIT
using (var scope = app.Services.CreateScope())
{
    var receiver1 = scope.ServiceProvider.GetRequiredService<RabbitReceiver>();
    _ = receiver1.GetReceiverAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

app.MapControllers();
builder.Configuration.AddEnvironmentVariables();
string port = Environment.GetEnvironmentVariable("AZURESERVICE_PORT") ?? "5003";
app.Run($"http://*:{port}");

