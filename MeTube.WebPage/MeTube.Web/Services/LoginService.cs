using System;
using System.Security.Claims;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace MeTube.Web.Services;

public class LoginService : ILoginService
{
    private readonly IRestService _restService;
    private readonly CustomAuthenticationService _authService;
    private readonly ProtectedLocalStorage _protectedLocalStorage;
    public LoginService(IRestService restService, CustomAuthenticationService customAuthenticationService, ProtectedLocalStorage protectedLocalStorage)
    {
        _restService = restService;
        _authService = customAuthenticationService;
        _protectedLocalStorage = protectedLocalStorage;
    }
    public async Task<int> PostLogin(BasicUserIdentifier userIdentifier) // This communicates with the api to login user and get token pluss ading it to localbrowserstorage
    {
        try
        {
            //var response = await _httpClient.PostAsJsonAsync("https://localhost:5001/user/", new MeTube.Entity.DTOs.UserDTO { Email = email, Password = password }); // Här vill vi använda automapper för att göra om till UserDTO
            var response = await _restService.PostAsync("https://localhost:5001/user/", userIdentifier);
            var apiResponse = await response.Content.ReadFromJsonAsync<AuthenticatedUser>();

            if (((int)response.StatusCode) == 200 && apiResponse != null)
            {
                await _restService.AddAuthentication(apiResponse.Token);
                _authService.CurrentUser = new System.Security.Claims.ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                  new Claim(ClaimTypes.Name, apiResponse.Email),
                  new Claim(ClaimTypes.NameIdentifier, apiResponse.Id.ToString()),
                  new Claim(ClaimTypes.Role, apiResponse.Role.ToString()),
                  new Claim("Token", apiResponse.Token),
              }, "Custom Authentication"));
                await _protectedLocalStorage.SetAsync("AuthUser", apiResponse);
            }
            return (int)response.StatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return 500;
        }
    }
}
