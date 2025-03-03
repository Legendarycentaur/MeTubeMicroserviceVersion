using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthenticationService.Entities;
using AuthenticationService.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationService.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public JwtService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    public string GenerateToken(AuthenticatedUser user)
    {
        System.Console.WriteLine("Generating token....");
        var issuer = _configuration["JwtConfig:Issuer"];
        var audience = _configuration["JwtConfig:Audience"];
        var key = _configuration["JwtConfig:Key"];
        System.Console.WriteLine(issuer);
        System.Console.WriteLine(audience);
        System.Console.WriteLine(key);
        System.Console.WriteLine($"Email: {user.Email}");
        System.Console.WriteLine($"Id: {user.Id}");
        System.Console.WriteLine($"Role: {user.Role}");
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
              new Claim(JwtRegisteredClaimNames.Name, user.Email),
              new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
              new Claim(ClaimTypes.Role, user.Role)
          }),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)), SecurityAlgorithms.HmacSha512Signature),

        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(securityToken);
        System.Console.WriteLine("Access Token: " + accessToken);
        return accessToken;
    }

    public string? GetCurrentToken()
    {
        var header = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
        return header.Substring("Bearer ".Length).Trim();
    }

    public int? GetTokenExpiration()
    {
        var token = GetCurrentToken();
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

        var expiryClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp)?.Value;
        var expirationTime = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expiryClaim)).UtcDateTime;
        return (int)(expirationTime - DateTime.UtcNow).TotalSeconds;
    }
}
