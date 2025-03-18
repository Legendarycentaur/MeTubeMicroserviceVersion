using Ocelot.DependencyInjection;
using Ocelot.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
});
builder.Services.AddOpenApi();
var baseUrl = Environment.GetEnvironmentVariable("OCELOT_BASE_URL") ?? "http://localhost:5000";
var endingofadress = Environment.GetEnvironmentVariable("OCELOT_ENDING_OF_ADRESS") ?? "";
var ocelotConfig = File.ReadAllText("ocelot.json");
ocelotConfig = ocelotConfig.Replace("__OCELOT_BASEURL__", baseUrl); // Replace BaseUrl placeholder
ocelotConfig = ocelotConfig.Replace("__OCELOT_ENDING_OF_ADRESS__", endingofadress); // Replace EndingOfAdress placeholder
File.WriteAllText("ocelot.json", ocelotConfig);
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