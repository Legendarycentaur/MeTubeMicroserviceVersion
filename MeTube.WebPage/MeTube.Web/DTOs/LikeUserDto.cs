using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeTube.Entity.DTOs
{
    public class LikeUserDto
    {
        public string Email { get; set; }
        public int UserId { get; set; }

        public LikeUserDto(string _email, int _userid)
        {
            this.Email = _email;
            this.UserId = _userid;
        }

        public LikeUserDto() { }
    }
}
