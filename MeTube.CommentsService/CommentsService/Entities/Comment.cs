public class Comment
{
    public int Id { get; set; } = 0;
    public int UserId { get; set; } = 0;
    public int VideoId { get; set; } = 0;
    public string Content { get; set; } = string.Empty;
    public DateTime DateTime { get; set; } = DateTime.Now;

    private Comment(string content, int videoId)
    {
        this.Content = content;
        this.VideoId = videoId;
    }

    //public User? User { get; set; } = null; 
    //public Video? Video { get; set; } = null;

    public Comment()
    {
    }
    public static Comment Create(string content, int videoId)
    {
        return new Comment(content, videoId);
    }
}