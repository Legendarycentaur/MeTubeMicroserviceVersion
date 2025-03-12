using System;

namespace MeTube.Web.DTOs;

public class VideoRecommendedDTO
{
    public int Id { get; set; } = 0;
    public string Genre { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author{ get; set; } = string.Empty;
}
