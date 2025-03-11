namespace MeTube.Web.Entities{
    public class Video{
        public int Id { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public int GenreId { get; set; } = 0;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // public string imagePath { get; set; } = string.Empty;
        public Video(){}
        public Video Create(int Id, int UserId, int GenreId, string Title, string Description){
            return new Video{
                Id = Id,
                UserId = UserId,
                GenreId = GenreId,
                Title = Title,
                Description = Description
            };
        }
    }
}