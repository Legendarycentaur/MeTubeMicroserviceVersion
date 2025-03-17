using System;
using System.ComponentModel.DataAnnotations;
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
    public static User CreateUser(CreateUserDTO createUserDto)
    {
        int roleId;
        switch (createUserDto.Role)
        {
            case "Admin":
                roleId = 1;
                break;
            case "User":
                roleId = 2;
                break;
            default:
                throw new ArgumentException($"Invalid role: {createUserDto.Role}");
        }

        return User.Create(createUserDto.Email, createUserDto.Password, roleId); 
    }
}
