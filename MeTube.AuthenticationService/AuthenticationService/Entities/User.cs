using System;

namespace AuthenticationService.Entities;

public class User
{
    public int? Id { get; set; } = 0;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Role { get; set; } = string.Empty;
}
