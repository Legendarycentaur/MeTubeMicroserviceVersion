using System;

namespace MeTube.Web.Entities;

public class History
{
    public int UserId { get; set; } = 0;
    public int  Id { get; set; } = 0;
    public int VideoId { get; set; } = 0;
    public DateTime DateTime { get; set; } = DateTime.Now;
    public int Duration { get; set; } = 0;
    public History(int userId, int videoId, DateTime dateTime, int duration)
    {
        this.UserId = userId;
        this.VideoId = videoId;
        this.DateTime = dateTime;
        this.Duration = duration;
    }
    public static History Create(int userId, int videoId)
    {
        return new History(userId, videoId, DateTime.Now, 0);
    }
}
