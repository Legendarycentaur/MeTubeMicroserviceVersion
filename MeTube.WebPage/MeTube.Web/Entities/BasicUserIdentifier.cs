using System;

namespace MeTube.Web.Entities;

public class BasicUserIdentifier
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    private BasicUserIdentifier(string email, string password)
    {
        this.Email = email;
        this.Password = password;
    }
    public static BasicUserIdentifier Create(string email, string password){
        return new BasicUserIdentifier(email, password);
    }
}
