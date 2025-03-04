using MeTube.Web.Components;
using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
using MeTube.Web.ViewModels;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient("API", options => options.BaseAddress = new Uri("http://localhost:5000/api/"));//should have correct adress for interna docker probably. 
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddScoped<IRestService, RestService>();
builder.Services.AddScoped<VideoVM>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

int? WEBPAGE_PORT = app.Configuration.GetValue<int?>("WEBPAGE_PORT") ?? 5114;
Console.WriteLine($"VideoService online and listening on port {(int)WEBPAGE_PORT}.");
app.Run($"http://*:{(int)WEBPAGE_PORT}");
