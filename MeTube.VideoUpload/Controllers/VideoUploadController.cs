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
        public VideoUploadController(IUploadService uploadService)
        {
            _uploadService = uploadService;
        }

        [HttpGet]
        public async Task<ActionResult> HealthCheck()
        {
            return Ok("Healthy");
        }

        [HttpPost]
        public async Task<ActionResult> UploadVideo( string? UserID = null, string? description= null, string? genreId= null, string? title= null)
        {
            if (Request is null)
            {
                return BadRequest("No file uploaded");
            }
            if (string.IsNullOrEmpty(UserID))
            {
                return BadRequest("No UserId given");
            }
            if (string.IsNullOrEmpty(description))
            {
                return BadRequest("No description given");
            }
            if (string.IsNullOrEmpty(genreId))
            {
                return BadRequest("No genreId given");
            }
            if (string.IsNullOrEmpty(title))
            {
                return BadRequest("No title given");
            }
            
            Stream? filestream = Request.Body;
            string? fileContentType = Request.ContentType;
            
            List<string>? result = await _uploadService.UploadVideo(filestream, fileContentType);

            return Ok("file/s uploaded");
        }



        
    }
}
