using System.ComponentModel;
using AutoMapper;
using MeTube.UserService.Data;
using MeTube.VideoUpload.DTOs;
using MeTube.VideoUpload.Entities;
using MeTube.VideoUpload.Services;
using MeTube.VideoUpload.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Net.Http.Headers;

namespace MeTube.VideoUpload.Controllers
{
    [Route("")]
    [ApiController]
    public class VideoUploadController : ControllerBase
    {
        IUploadService _uploadService;
        ApplicationDbContext _context;
        IStreamingService _streamingService;
        private IMapper _mapper;

        private int from = 1;
        private int to = 10;
        public VideoUploadController(IUploadService uploadService, ApplicationDbContext context, IMapper mapper, IStreamingService streamingService)
        {
            _uploadService = uploadService;
            _context = context;
            _mapper = mapper;
            _streamingService = streamingService;
        }

        [HttpGet]
        public async Task<ActionResult> HealthCheck()
        {
            return Ok("Healthy");
        }
/// <summary>
/// Used to UPLOAD a Video and its image to the server. The request needs parameters "UserId" "GenreId" "Description" "Title" and the files to be uploaded in one stream.
/// </summary>
/// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> UploadVideo()
        {
            if (Request is null)
            {
                return BadRequest("No file uploaded");
            }

            Stream? filestream = Request.Body;
            string? fileContentType = Request.ContentType;
            List<string> uploadedFiles = new List<string>();

            await _uploadService.Upload(filestream, fileContentType);


            try{
                if(_uploadService.videoFilePaths.Count == _uploadService.imageFilePaths.Count)
                {
                    for(int i = 0; i< _uploadService.videoFilePaths.Count; i++)
                    {
                        string videopath = _uploadService.videoFilePaths[i];
                        string imagepath = _uploadService.imageFilePaths[i];
                        uploadedFiles.Add(videopath);
                        uploadedFiles.Add(imagepath);
                        if (_uploadService.UserId == 0)
                        {
                            return BadRequest("No UserId given");
                        }
                        if ( _uploadService.GenreId == 0)
                        {
                            return BadRequest("No GenreId given");
                        }
                        if (string.IsNullOrEmpty(_uploadService.Description))
                        {
                            return BadRequest("No Description given");
                        }

                        if (string.IsNullOrEmpty(_uploadService.Title))
                        {
                            return BadRequest("No Title given");
                        }
                        _context.Add(Video.Create(_uploadService.UserId, _uploadService.GenreId, _uploadService.Title, _uploadService.Description, videopath, imagepath));
                    }
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _context.Dispose();
                return BadRequest("Error saving file/s");
            }



            return Ok(uploadedFiles);
        }


        //Will have to change for streaming probably
        // [HttpGet("{id}")]
        // public async Task<ActionResult> GetVideo(int id)
        // {
        //     var video = await _context.Videos.FindAsync(id);
        //     if (video is null)
        //     {
        //         return NotFound("Video not found");
        //     }
        //     return Ok(_mapper.Map<VideoDataDTO>(video));
        // }
/// <summary>
/// Used for getting a video stream. 
/// </summary>
/// <param name="id"></param>
/// <returns>Stream</returns>
        [HttpGet("stream/{id}")]
        public async Task<IResult> GetVideoStream(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            Console.WriteLine(video);
            if (video is null)
            {
                return Results.NotFound("Video Specified Not found");
            }
            Stream videoStream = await _streamingService.stream(video.VideoPath);
            Console.WriteLine(videoStream.CanRead);
            if(videoStream is null)
            {
                return Results.NotFound("Video not found");
            }
            return Results.Stream(videoStream, "video/mp4", enableRangeProcessing: true);
            
        }
        [HttpGet("streamImage/{id}")]
        public async Task<IResult> GetImageStream(int id){
            var video = await _context.Videos.FindAsync(id);
            if (video is null)
            {
                return Results.NotFound("Video Specified Not found");
            }
            string extention = Path.GetExtension(video.ImagePath).Replace('.', ' ').Trim();
            if(video.ImagePath is null)
            {
                return Results.NotFound("Image not found");
            }
            Stream imageStream = await _streamingService.stream(video.ImagePath);
            if(imageStream is null)
            {
                return Results.NotFound("Image not found");
            }
            
            return Results.Stream(imageStream, $"image/png");
        }
        
        [HttpPost("getvideometadata")]
        public async Task<IActionResult> GetVideoMetadata([FromBody] List<int> videoIds)
        {
            Console.WriteLine(videoIds);
            List<Video> videos = new List<Video>();
            foreach (var id in videoIds)
            {
                var video = await _context.Videos.FindAsync(id);
                if (video is not null)
                {
                    videos.Add(video);
                }
            }
            if (videos.Count == 0)
            {
                return NotFound("No videos found");
            }
            return Ok(_mapper.Map<List<Video>>(videos));

        }
        /// <summary>
        /// Used to get all videos from the database maybe within a span of specified values (NOT TESTABLE YET)
        /// </summary>
        /// <param name="start"></param>
        /// <param name="additional"></param>
        /// <param name="generId"></param>
        /// <returns></returns>
        [HttpGet("GetAllVideos/{start?}/{additional?}/{generId?}")]
        public async Task<ActionResult> GetAllVideos(int? start, int? additional, int? generId)
        {
            if (start is not null && additional is not null)
            {
                from = Math.Abs((int)start);
                to = from + Math.Abs((int)additional);
            }
            else if (start is not null)
            {
                from = Math.Abs((int)start);
                to = from + 10;
            }

            List<Video>? videos = new List<Video>();
            
            while(videos.Count < to - from + 1)
            {
                try{
                    if(generId != null)
                    {
                        videos.AddRange(await _context.Videos.Where(v => v.GenreId == generId).Skip(from - 1).Take(to - from + 1).ToListAsync());
                        if(videos.Count != to-from+1){
                            generId = null;   
                        }
                    }
                    else
                    {
                        if(await _context.Videos.CountAsync() > 0){
                            videos.AddRange(await _context.Videos.Skip(from - 1).Take(to - from + 1 - videos.Count).ToListAsync());
                        }
                        else videos = null; break;
                        
                    }
                }
                catch{
                    videos = await _context.Videos.ToListAsync();
                }
            }

            if (videos is null)
            {
                return NotFound("No videos found");
            }
            // return Ok(videos);
            return Ok(_mapper.Map<List<VideoRecommendedDTO>>(videos));
        }

        [HttpPost("GetRecomendedVideos/{additional?}")]
        public async Task<ActionResult> GetRecomendedVideos([FromBody] int userId,[FromRoute] int? additional)
        {
            if (userId <= 0)
            {
                return Unauthorized("User must be logged in to get recommendations.");
            }

            // Get the genres the user has liked the most
            var preferredGenres = await _context.Likes
                .Where(like => like.UserId == userId)
                .Join(_context.Videos, like => like.VideoId, video => video.Id, (like, video) => video.GenreId)
                .GroupBy(genreId => genreId)
                .OrderByDescending(group => group.Count())
                .Select(group => group.Key)
                .ToListAsync();

            List<Video> recommendedVideos = new List<Video>();

            if (preferredGenres.Any())
            {
                // Get videos from the preferred genres, excluding already liked videos
                recommendedVideos = await _context.Videos
                    .Where(video => preferredGenres.Contains(video.GenreId) &&
                                    !_context.Likes.Any(like => like.UserId == userId && like.VideoId == video.Id))
                    .OrderBy(v => Guid.NewGuid()) // Randomized selection
                    .Take(additional ?? 10)
                    .ToListAsync();
            }
            else
            {
                // If the user hasn't liked any videos, recommend the most popular videos
                recommendedVideos = await _context.Videos.Take(additional ?? 10).OrderByDescending(v=>v.Likes).ToListAsync();
            }

            return Ok(_mapper.Map<List<VideoRecommendedDTO>>(recommendedVideos));
        }

        [HttpGet("getvideosbyuser/{userId}")]
        public async Task<ActionResult> GetVideos(int userId)
        {
            var videos = await _context.Videos.Where(v=>v.UserId == userId).ToListAsync();
            if (videos is null)
            {
                return NotFound("Video not found");
            }
            return Ok(_mapper.Map<List<VideoDataDTO>>(videos));
        }
/// <summary>
/// Used to delete a video from the database (NOT TESTABLE YET)
/// </summary>
/// <param name="id"></param>
/// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteVideo(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video is null)
            {
                return NotFound("Video not found");
            }
            //Need to remove video fro blobstorage too here when blobs are implemented.
            _context.Remove(video);
            await _context.SaveChangesAsync();
            return Ok("Video deleted");
        }
/// <summary>
/// Used to update a video in the database 
/// </summary>
/// <param name="videoData"></param>
/// <returns></returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateVideo([FromBody] VideoDataDTO videoData)
        {
            var recievedVideo = _mapper.Map<Video>(videoData);
            if (recievedVideo is null)
            {
                return BadRequest("No valid video data recieved");
            }
            var video = await _context.Videos.FindAsync(recievedVideo.Id);
            if (video is null)
            {
                return NotFound("Video not found");
            }
            if(videoData.UserId != null)
            {
                video.UserId = recievedVideo.UserId;
            }
            if(videoData.GenreId != null)
            {
                video.GenreId = recievedVideo.GenreId;
            }
            if(!string.IsNullOrEmpty(videoData.Title))
            {
                video.Title = recievedVideo.Title;
            }
            if(!string.IsNullOrEmpty(videoData.Description))
            {
                video.Description = recievedVideo.Description;
            }
            Console.WriteLine(video.ToString());
            _context.Update(video);
            await _context.SaveChangesAsync();
            return Ok("Video updated");
        }



    }
}
