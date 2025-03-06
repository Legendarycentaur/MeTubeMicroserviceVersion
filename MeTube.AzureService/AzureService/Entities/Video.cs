using System;

namespace AzureService.Entities;

public class Video
{
    public int Id { get; set; } = 0;
    public int UserId { get; set; } = 0;
    public int GenreId { get; set; } = 0;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string VideoPath { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;

  
    public Video(string title, string description, int genreId, int userId, string videoPath, string imagePath)
    {
        this.Title = title;
        this.Description = description;
        this.GenreId = genreId;
        this.UserId = userId;
        this.VideoPath = videoPath;
        this.ImagePath = imagePath;
    }

    public Video()
    {

    }
}
