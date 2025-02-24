using System.ComponentModel;
using MeTube.UserService.Data;
using MeTube.VideoUpload.Entities;
using MeTube.VideoUpload.Services;
using MeTube.VideoUpload.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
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
        public async Task<ActionResult> UploadVideo(int UserId = 0, int GenreId = 0, string? description= null,  string? title= null)
        {
            if (Request is null)
            {
                return BadRequest("No file uploaded");
            }
            if ( UserId == 0)
            {
                return BadRequest("No UserId given");
            }
            if (string.IsNullOrEmpty(description))
            {
                return BadRequest("No description given");
            }
            if ( GenreId == 0)
            {
                return BadRequest("No genreId given");
            }
            if (string.IsNullOrEmpty(title))
            {
                return BadRequest("No title given");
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
                        _context.Add(Video.Create(UserId, GenreId, title, description, videopath, imagepath));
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



        
    }
}
