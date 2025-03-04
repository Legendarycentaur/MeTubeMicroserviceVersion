using MeTube.UI.ViewModels.UserManagement;
using MeTube.Web;
using MeTube.Web.Components;
using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
using MeTube.Web.ViewModels;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient("API", options => options.BaseAddress = new Uri("http://localhost:5000/api/"));//should have correct adress for interna docker probably. 
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();


//Services
builder.Services.AddScoped<IRestService, RestService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<CustomAuthenticationService>();

builder.Services.AddScoped<CustomAuthenticationStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthenticationStateProvider>());

//ViewModels
builder.Services.AddScoped<VideoVM>();
builder.Services.AddScoped<UserManagementVM>();
builder.Services.AddScoped<LoginVM>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
