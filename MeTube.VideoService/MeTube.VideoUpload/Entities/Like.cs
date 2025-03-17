using System;
using Microsoft.Identity.Client;
using Microsoft.Net.Http.Headers;

namespace MeTube.VideoUpload.Entities;

public class Like
{
        public int UserId { get; set; } = 0;
        public int VideoId { get; set; } = 0;
        public DateTime DateTime { get; set; } = DateTime.Now;
        public Video Video {get; set;}
}
