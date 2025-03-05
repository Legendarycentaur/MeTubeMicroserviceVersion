using System;
using System.Net;

namespace MeTube.Web.Entities;

public class AuthResult
{

    public AuthenticatedUser? User { get; set; } = null;
    public HttpStatusCode StatusCode { get; set; }
    public AuthResult()
    {
        
    }
}
