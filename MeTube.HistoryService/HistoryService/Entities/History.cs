using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HistoryService.Entities
{
    public class History
    {
        

        [Required]
        public int UserId { get; set; }  // Vi lagrar endast UserId, hämtar detaljer via UserService

        [Required]
        public int VideoId { get; set; } // Vi lagrar endast VideoId, hämtar detaljer via VideoService

        [Required]
        public DateTime DateTime { get; set; } = DateTime.UtcNow;

        public int Duration { get; set; }

        // Ingen direkt koppling till User eller Video eftersom de är separata tjänster
        [JsonConstructor]
        public History(int userId, int videoId, DateTime dateTime, int duration)
        {
            this.UserId = userId;
            this.VideoId = videoId;
            this.DateTime = dateTime;
            this.Duration = duration;
        }

        public static History Create(int userId, int videoId)
        {
            return new History(userId, videoId, DateTime.UtcNow, 0);
        }
        
        public void Update(DateTime? dateTime, int? duration)
        {
            if (dateTime.HasValue)
                this.DateTime = dateTime.Value;

            if (duration.HasValue)
                this.Duration = duration.Value;
        }

    }
}

