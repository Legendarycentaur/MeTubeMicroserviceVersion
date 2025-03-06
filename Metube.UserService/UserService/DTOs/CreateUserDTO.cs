using System;
using System.ComponentModel.DataAnnotations;
using MeTube.UserService.Entities;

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
    public Role? Role{ get; set; } = null;

}
