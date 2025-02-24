using MeTube.VideoUpload.Services;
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
        UploadService _uploadService;
        public VideoUploadController(UploadService uploadService)
        {
            _uploadService = uploadService;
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
                return BadRequest("File is null");
            }
            
            Stream? filestream = Request.Body;
            string? filename = Request.ContentType;
            
            List<string>? result = await _uploadService.UploadVideo(filestream, filename);

            return Ok("file/s uploaded");
        }

        
    }
}
