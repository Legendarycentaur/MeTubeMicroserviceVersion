using System;
using AuthenticationService.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Services.Interfaces;

public interface IAuthentication
{
    Task<AuthResult?> AuthenticateAsync(User loginRequest);
    public Task<string> GetToken();
        
}
