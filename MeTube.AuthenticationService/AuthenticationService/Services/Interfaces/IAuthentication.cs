using System;
using AuthenticationService.Entities;

namespace AuthenticationService.Services.Interfaces;

public interface IAuthentication
{
    Task<AuthResult?> AuthenticateAsync(User loginRequest);
}
