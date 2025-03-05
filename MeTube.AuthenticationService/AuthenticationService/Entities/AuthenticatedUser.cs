using System;

namespace AuthenticationService.Entities;

public class AuthenticatedUser
{
    public int? Id { get; set; } = 0;
    public string Email { get; set; } = null!;
    public string Token { get; set; } = null!;
    public string Role { get; set; } = null;
    private AuthenticatedUser(string email, string role, int? id, string token)
    {
        this.Id = id;
        this.Role = role;
        this.Email = email;
        this.Token = token;
    }
    public AuthenticatedUser(){}

    public static AuthenticatedUser Create(User user, string token)
    {
        return new AuthenticatedUser(user.Email, user.Role, user.Id,token);
    }
}
