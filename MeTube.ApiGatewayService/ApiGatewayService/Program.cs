using Ocelot.DependencyInjection;
using Ocelot.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
});
builder.Services.AddOpenApi();
builder.Configuration.AddJsonFile("ocelot.json", optional:false);
builder.Services.AddOcelot(builder.Configuration);
var app = builder.Build();

app.UseOcelot().Wait();
// Configure the HTTP request pipeline.
int user_port = 5000; 
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
}
else
{
    user_port = app.Configuration.GetValue<int>("User_Port");
}

app.UseHttpsRedirection();

// int? user_port = app.Configuration.GetValue<int?>("User_Port")
app.Run($"http://0.0.0.0:{user_port}");

