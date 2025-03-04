using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using AuthenticationService.Entities;
using AuthenticationService.Services.Interfaces;

namespace AuthenticationService.Services;

public class Authentication : IAuthentication
{
    private readonly IJwtService _jwtService;
    public Authentication(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }
    public async Task<AuthenticatedUser?> AuthenticateAsync(User user)
    {

        if (!IsValidEmail(user.Email) || user.Password.Contains("\"")) return null;

        string? userApi = Environment.GetEnvironmentVariable("USER_API");
        string getUrl = $"{userApi}/identifier?email={user.Email}&password={user.Password}";
        if (getUrl is null) return null;
        using (var client = new HttpClient())
        {
            var response = await client.GetAsync($"{getUrl}");
            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            Console.WriteLine("Content: " + content);
            JsonDocument doc = JsonDocument.Parse(content);
            int status = doc.RootElement.GetProperty("status").GetInt32();
            if(status == 404) return null;

            AuthenticatedUser? userAccount = JsonSerializer.Deserialize<AuthenticatedUser?>(content, options);
            if (userAccount is null) return null;
            var accessToken = _jwtService.GenerateToken(userAccount);
            userAccount.Token = accessToken;
            return userAccount;
        }
    }

    public bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
    }
}
