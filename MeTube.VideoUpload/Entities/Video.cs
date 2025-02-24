using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeTube.VideoUpload.Entities;

public class Video
    {
        public int Id { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public int GenreId { get; set; } = 0;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string VideoPath { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        [NotMapped]
        public bool IsDeleting { get; set; } = false;
    }
