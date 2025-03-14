using System;

namespace MeTube.Web.Entities;

public class VideoRecomended
{
    public int Id { get; set; } = 0;
    public string GenreName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string imageUrl { get; set; } = string.Empty;
    public VideoRecomended(){}
    public static VideoRecomended Create(int Id, string GenreName, string Title, string AuthorName, string videoUrl){
        return new VideoRecomended{
            Id = Id,
            GenreName = GenreName,
            Title = Title,
            AuthorName = AuthorName,
            imageUrl = videoUrl
        };
    }
}
