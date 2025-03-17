using System;
using System.ComponentModel.DataAnnotations;
using MeTube.VideoUpload.Entities;

namespace MeTube.VideoUpload.Entities;

public class BasicUser
{
    [Required]
    public string Email { get; set; } = string.Empty;
    public Role? Role{ get; set; } = null;
}
