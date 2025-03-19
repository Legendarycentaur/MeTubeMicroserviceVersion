using MeTube.UI.Services;
using MeTube.UI.Services.Interfaces;
using MeTube.UI.ViewModels.UserHistory;
using MeTube.UI.ViewModels.UserManagement;
using MeTube.Web;
using MeTube.Web.Components;
using MeTube.Web.Helpers;
using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
using MeTube.Web.ViewModels;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.WebHost.ConfigureKestrel(options => {
            options.Limits.MaxRequestBodySize = long.MaxValue;
            options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(2);
        });

builder.Services.AddHttpClient("API", options => {options.BaseAddress = new Uri("http://"+Environment.GetEnvironmentVariable("HOSTNAME")+":5000/api/"); options.Timeout = TimeSpan.FromMinutes(2);options.MaxResponseContentBufferSize = int.MaxValue;});//should have correct adress for interna docker probably. 
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();


//Services
builder.Services.AddScoped<IRestService, RestService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<CustomAuthenticationService>();
builder.Services.AddScoped<ILikeService, LikeService>();

builder.Services.AddScoped<CustomAuthenticationStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthenticationStateProvider>());
builder.Services.AddScoped<IFileValidator, FileValidator>();
//ViewModels
builder.Services.AddScoped<VideoVM>();

builder.Services.AddScoped<HomeVM>();
builder.Services.AddScoped<HistoryVM>();
builder.Services.AddScoped<UploadVM>();
builder.Services.AddScoped<ProfileVM>();

builder.Services.AddScoped<UserManagementVM>();
builder.Services.AddScoped<UserHistoryVM>();
builder.Services.AddScoped<LoginVM>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

string WEBPAGE_PORT = Environment.GetEnvironmentVariable("WEBPAGE_PORT") ?? "5114";
Console.WriteLine($"VideoService online and listening on port {WEBPAGE_PORT}.");
app.Run($"http://*:{WEBPAGE_PORT}");
