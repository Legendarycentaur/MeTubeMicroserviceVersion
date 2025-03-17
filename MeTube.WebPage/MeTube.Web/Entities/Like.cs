using System;

namespace MeTube.Web.Entities;

public class Like
{
        public int UserId { get; set; } = 0;
        public int VideoId { get; set; } = 0;
        public DateTime DateTime { get; set; } = DateTime.Now;

        public Like()
        {
        }
        public Like(int _UserId, int _VideoId)
        {
            this.UserId = _UserId;
            this.VideoId = _VideoId;
        }
}
