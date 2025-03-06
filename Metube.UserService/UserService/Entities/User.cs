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
}
