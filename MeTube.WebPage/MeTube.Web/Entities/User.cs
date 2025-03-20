using System;
using System.Text.Json.Serialization;

namespace MeTube.Web.Entities;

public class User
{
    public int Id { get; set; } = 0;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    //TODO Remove
    public bool IsCollapsed { get; set; } = true;
    public User(){}
    private User(string email, string password, string role)
    {
        this.Email = email;
        this.Password = password;
        this.Role = role;
    }

    public static User Create(string email, string password, string role)
    {
        return new User(email, password, role);
    }
}
