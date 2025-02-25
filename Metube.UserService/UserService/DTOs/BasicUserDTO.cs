using System;
using System.ComponentModel.DataAnnotations;

namespace UserService.DTOs;

public class BasicUserDTO
{
    [Required]
    public string Email { get; set; } = string.Empty;
}
