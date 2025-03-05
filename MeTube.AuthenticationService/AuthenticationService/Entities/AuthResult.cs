using System;
using System.Net;

namespace AuthenticationService.Entities;

public class AuthResult
{
    public AuthenticatedUser? User { get; set; } = null;
    public HttpStatusCode StatusCode { get; set; } 

    private AuthResult(HttpStatusCode statusCode, AuthenticatedUser? user = null)
    {
        this.StatusCode = statusCode;
        this.User = user;
    }
    public static AuthResult Create(HttpStatusCode statusCode, AuthenticatedUser? user = null){
        return new AuthResult(statusCode, user);
    }
}
