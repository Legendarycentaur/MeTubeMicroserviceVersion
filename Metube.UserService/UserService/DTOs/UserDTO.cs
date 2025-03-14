using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace MeTube.UserService.DTOs
{
    public class UserDTO
    {
        public int? Id { get; set; } = 0;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null;
        // public int? totalLikes { get; set; } = 0;
        
    }
}
