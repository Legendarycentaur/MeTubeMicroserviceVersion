using System;

namespace MeTube.VideoUpload.Entities;

public class Like
{
        public int UserId { get; set; } = 0;
        public int VideoId { get; set; } = 0;
        public DateTime DateTime { get; set; } = DateTime.Now;
}
