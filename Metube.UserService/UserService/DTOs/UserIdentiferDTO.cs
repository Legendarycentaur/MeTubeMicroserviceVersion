using System;
using System.ComponentModel.DataAnnotations;

namespace UserService.DTOs;

public class UserIdentiferDTO
{
    [Required]
    public int Id { get; set; } = 0;
    [Required]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Role { get; set; } = string.Empty;
}
