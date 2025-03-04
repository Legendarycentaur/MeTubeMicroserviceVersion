using System;
using System.Net;
using MeTube.Web.Entities;

namespace MeTube.Web.Services.IServices;

public interface ILoginService
{
    Task<HttpStatusCode> PostLogin(BasicUserIdentifier userIdentifier);
    //Task<int> PostCreateUser(LoginUser user);
    //Task LogoutUser();
    Task CheckForExistingUser();
    //Task<AuthenticatedUser>? GetAuthenticatedUser();
}
