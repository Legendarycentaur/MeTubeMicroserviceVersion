using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MeTube.Entity.DTOs;

namespace MeTube.Web.DTOs
{
    public class VideoLikeDTO
    {
        public int LikeCount { get; set; }
        public bool IsLiked { get; set; }
        public List<LikeUserDto>? LikedUsers { get; set; }
    }
}
