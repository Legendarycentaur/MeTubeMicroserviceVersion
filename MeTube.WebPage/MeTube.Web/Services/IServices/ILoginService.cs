using System;
using System.Net;
using MeTube.Web.Entities;

namespace MeTube.Web.Services.IServices;

public interface ILoginService
{
    Task<HttpStatusCode> PostLogin(BasicUserIdentifier userIdentifier);
    Task LogoutUser();
    Task CheckForExistingUser();
    Task<int> PostCreateUser(BasicUserIdentifier user);
    //Task<AuthenticatedUser>? GetAuthenticatedUser();
}
