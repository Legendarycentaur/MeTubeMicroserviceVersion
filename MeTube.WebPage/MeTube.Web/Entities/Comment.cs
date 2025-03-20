namespace MeTube.Web.Entities
{
    public class Comment
    {
        public int Id { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public int VideoId { get; set; } = 0;
        public string Content { get; set; } = string.Empty;
        public DateTime DateTime { get; set; } = DateTime.Now;

        private Comment(string content, int videoId, int userId)
        {
            this.Content = content;
            this.VideoId = videoId;
            this.UserId = userId;
        }

        public Comment()
        {
        }
        public static Comment Create(string content, int videoId, int userId)
        {
            return new Comment(content, videoId, userId);
        }
    }
}
