using MeTube.GenreService.Data;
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

builder.Services.AddControllers();


builder.Services.AddOpenApi();

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5002);
});

var app = builder.Build();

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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseRouting(); // Registrera routing
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});


app.Run();


