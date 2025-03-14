using System;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using AuthenticationService.Entities;
using Microsoft.AspNetCore.Mvc;
using AuthenticationService.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AuthenticationService.Services;

public class Authentication : IAuthentication
{
    private readonly IJwtService _jwtService;
    public Authentication(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }
    public async Task<AuthResult?> AuthenticateAsync(User user)
    {

        if (user.Password.Contains("\"")) return null;

        string? userApi = Environment.GetEnvironmentVariable("USER_API");
        if (userApi is null) return null;
        string getUrl = $"{userApi}/identifier?email={user.Email}&password={user.Password}";
        System.Console.WriteLine("Get URL: " + getUrl);
        using (var client = new HttpClient())
        {
            var response = await client.GetAsync($"{getUrl}");
            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            System.Console.WriteLine("Response: " + response.StatusCode);


            if(response.StatusCode != HttpStatusCode.OK) return AuthResult.Create(response.StatusCode);

            AuthenticatedUser? userAccount = JsonSerializer.Deserialize<AuthenticatedUser?>(content, options);
            if (userAccount is null) return null;
            userAccount.Token = _jwtService.GenerateToken(userAccount);

            return AuthResult.Create(response.StatusCode, userAccount);
        }
    }
    public async Task<string> GetToken()
    {
        return _jwtService.GetCurrentToken();
    }


   
}
