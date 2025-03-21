namespace MeTube.Web.Entities
{
    public class Video
    {
        public int Id { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public string Genre { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string VideoPath { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public bool IsDeleting { get; set; } = false;
        public long Likes { get; set; } = 0;
     

        public Video(){}
        public static Video Create(int Id, int UserId, string Genre, string Title, string Description, string VideoPath, string ImagePath, long Likes){
            return new Video{
                Id = Id,
                UserId = UserId,
                Genre = Genre,
                Title = Title,
                Description = Description,
                VideoPath = VideoPath,
                ImagePath = ImagePath,
                Likes = Likes
            };
        }
    }
}