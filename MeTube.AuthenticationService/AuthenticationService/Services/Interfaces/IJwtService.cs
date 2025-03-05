using System;
using AuthenticationService.Entities;

namespace AuthenticationService.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(AuthenticatedUser user);
    string? GetCurrentToken();
    int? GetTokenExpiration();
}
