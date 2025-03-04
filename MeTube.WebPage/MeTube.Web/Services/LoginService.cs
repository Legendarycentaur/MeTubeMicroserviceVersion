using System;
using System.Net;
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
    public async Task<HttpStatusCode> PostLogin(BasicUserIdentifier userIdentifier) // This communicates with the api to login user and get token pluss ading it to localbrowserstorage
    {
        try
        {
            //var response = await _httpClient.PostAsJsonAsync("https://localhost:5001/user/", new MeTube.Entity.DTOs.UserDTO { Email = email, Password = password }); // Här vill vi använda automapper för att göra om till UserDTO
            var response = await _restService.PostAsync("auth", userIdentifier);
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
            return response.StatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return HttpStatusCode.InternalServerError;
        }
    }

    // public async Task LogoutUser()
    // {
    //     var user = await _protectedLocalStorage.GetAsync<UserLoginReturn>("AuthUser");
    //     try
    //     {
    //         if (_service.CurrentUser.Identity?.IsAuthenticated == true || user.Value != null)
    //         {
    //             await _protectedLocalStorage.DeleteAsync("AuthUser");
    //             _service.CurrentUser = new ClaimsPrincipal(new ClaimsIdentity());
    //         }
    //     }
    //     catch (Exception) { }
    // }

    public async Task CheckForExistingUser()
    {
        try
        {
            var authenticationUser = await _protectedLocalStorage.GetAsync<AuthenticatedUser>("AuthUser");


            if (authenticationUser.Success)
            {
                _authService.CurrentUser = new System.Security.Claims.ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                 new Claim(ClaimTypes.Name, authenticationUser.Value.Email),
                 new Claim(ClaimTypes.NameIdentifier, authenticationUser.Value.Id.ToString()),
                 new Claim(ClaimTypes.Role, authenticationUser.Value.Role),
                 new Claim("Token", authenticationUser.Value.Token),
             }, "Custom Authentication"));


                //_httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authenticationUser.Value?.Token);
                await _restService.AddAuthentication(authenticationUser.Value?.Token);
                var result = await _restService.GetAsync<HttpResponseMessage>("/user/validity/");
                if ((int)result.StatusCode != 200)
                {
                    //await LogoutUser();
                }
                else
                {

                }
            }
        }
        catch
        {

        }
    }

    /// <summary>
    /// Checks whether the user is authenticated and returns
    /// the role id to decide whether they're an admin or not
    /// </summary>
    /// <returns></returns>
    //  public async Task<AuthenticatedUser>? GetAuthenticatedUser()
    //  {
    //      if (_authService.CurrentUser.Claims.Count() == 0) return null;
    //      string tokenUrl = $"https://localhost:5001/auth/token";
    //      var token = await _restService.GetAsync<TokenResponse>(tokenUrl);

    //      var identity = _service.CurrentUser.Identity as ClaimsIdentity;
    //      if (identity is { IsAuthenticated: true })
    //      {

    //          return UserLoginReturn.CreateFromClaims(identity, token.Token); ;
    //      }
    //      return null;
    //  }
}
