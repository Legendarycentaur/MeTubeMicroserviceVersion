using System;
using System.ComponentModel.DataAnnotations;
using MeTube.UserService.Entities;

namespace UserService.DTOs;

public class BasicUserDTO
{
    [Required]
    public string Email { get; set; } = string.Empty;
    public Role? Role{ get; set; } = null;
}
