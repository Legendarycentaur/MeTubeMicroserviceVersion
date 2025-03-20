using System;
using MeTube.UserService.Entities;

namespace UserService.Entities;

public class User
{
    public int Id { get; set; } = 0;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int RoleId { get; set; } = 2;
    public Role? Role { get; set; } = null;
    public User(){}
    private User(string email, string password, int roleId)
    {
        this.Email = email;
        this.Password = password;
        this.RoleId = roleId;
    }

     public static User Create(string email, string password, int roleId)
    {
        return new User(email, password, roleId);
    }
}
