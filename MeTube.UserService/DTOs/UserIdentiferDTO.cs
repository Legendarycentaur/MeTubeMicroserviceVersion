using System;
using System.ComponentModel.DataAnnotations;

namespace MeTube.UserService.DTOs;

public class UserIdentiferDTO
{
    [Required]
    public int Id { get; set; } = 0;
     [Required]
    public int RoleId { get; set; } = 0;
}
