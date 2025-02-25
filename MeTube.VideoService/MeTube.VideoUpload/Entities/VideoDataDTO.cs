using System;

namespace MeTube.VideoUpload.Entities;

public class VideoDataDTO
{
    public int Id { get; set; } = 0;
    public int? UserId { get; set; } = 0;
    public int? GenreId { get; set; } = 0;
    public string? Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;

}
