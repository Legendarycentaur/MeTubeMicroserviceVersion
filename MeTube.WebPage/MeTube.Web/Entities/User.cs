using System;

namespace MeTube.Web.Entities;

public class User
{
    public int Id { get; set; } = 0;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    //TODO Remove
    public bool IsCollapsed { get; set; } = true;
}
