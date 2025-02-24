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
        public VideoUploadController(){
            
        }

        [HttpGet]
        public async Task<ActionResult> HealthCheck()
        {
            return Ok("Healthy");
        }

        [HttpPost]
        public async Task<ActionResult> UploadVideo()
        {
            var fileservice = new UploadService();
            var filestream = Request.Body;
            var filename = Request.ContentType;
            
            var result = await fileservice.UploadVideo(filestream, filename);

            if (filestream == null)
            {
                return BadRequest("File is null");
            }

            return Ok(result);
        }

        
    }
}
