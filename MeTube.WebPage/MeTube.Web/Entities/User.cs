using System;

namespace MeTube.Web.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    //TODO Remove
    public bool IsCollapsed { get; set; } = true;
}
