using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MeTube.UserService.Entities;
using UserService.Entities;

namespace UserService.DTOs;

public class CreateUserDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = string.Empty;
}
