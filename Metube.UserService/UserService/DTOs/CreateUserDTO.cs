using System;
using System.ComponentModel.DataAnnotations;

namespace UserService.DTOs;

public class CreateUserDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public int RoleId { get; set; } = 2;
}
