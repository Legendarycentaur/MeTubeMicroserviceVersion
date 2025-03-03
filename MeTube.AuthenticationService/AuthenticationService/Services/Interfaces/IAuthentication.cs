using System;
using AuthenticationService.Entities;

namespace AuthenticationService.Services.Interfaces;

public interface IAuthentication
{
    Task<AuthenticatedUser?> AuthenticateAsync(User loginRequest);
}
