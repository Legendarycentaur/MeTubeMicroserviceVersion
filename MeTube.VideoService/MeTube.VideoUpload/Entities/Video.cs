using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MeTube.VideoUpload.Entities;

public class Video
    {
        public int Id { get; set; } = 0;
        public int UserId { get; set; } = 0;
        public int GenreId { get; set; } = 0;
        [NotMapped]
        public string Genre { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string VideoPath { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;

        public long Likes { get; set; } = 0;

        //public List<Like> LikesList {get; set;}

        [NotMapped]
        public bool IsDeleting { get; set; } = false;
        public Video()
        {
        }
        public Video(int _UserId, int _GenreId, string _Title, string _Description, string _VideoPath, string _ImagePath)
        {
            this.UserId = _UserId;
            this.GenreId = _GenreId;
            this.Title = _Title;
            this.Description = _Description;
            this.VideoPath = _VideoPath;
            this.ImagePath = _ImagePath;
        }
        public static Video Create(int _UserId, int _GenreId, string _Title, string _Description, string _VideoPath, string _ImagePath)
        {
            return new Video(_UserId, _GenreId, _Title, _Description, _VideoPath, _ImagePath);
        }
    }
