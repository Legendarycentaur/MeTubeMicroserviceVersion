using System;
using System.ComponentModel.DataAnnotations;

namespace MeTube.UserService.DTOs;

public class BasicUserDTO
{
    [Required]
    public string Email { get; set; } = string.Empty;
}
