using System.ComponentModel;
using MeTube.UserService.Data;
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
    [Route("[controller]")]
    [ApiController]
    public class VideoUploadController : ControllerBase
    {
        IUploadService _uploadService;
        ApplicationDbContext _context;

        private int from = 0;
        private int to = 10;
        public VideoUploadController(IUploadService uploadService, ApplicationDbContext context)
        {
            _uploadService = uploadService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> HealthCheck()
        {
            return Ok("Healthy");
        }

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
                            return BadRequest("No genreId given");
                        }
                        if (string.IsNullOrEmpty(_uploadService.Description))
                        {
                            return BadRequest("No description given");
                        }
                        
                        if (string.IsNullOrEmpty(_uploadService.Title))
                        {
                            return BadRequest("No title given");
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
            
            

            return Ok((uploadedFiles, _uploadService.notuploadedFiles));
        }


        //Will have to change for streaming probably
        [HttpGet("{id}")]
        public async Task<ActionResult> GetVideo(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video is null)
            {
                return NotFound("Video not found");
            }
            return Ok(video);
        }
        
        [HttpGet("GetFirst10Videos")]
        public async Task<ActionResult> GetAllVideos()
        {
            var videos =  _context.Videos.ToList<Video>();
            videos = videos.GetRange(from, to);
            if (videos is null)
            {
                return NotFound("No videos found");
            }
            return Ok(videos);
        }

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


        
    }
}
