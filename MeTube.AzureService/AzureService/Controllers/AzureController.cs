using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AzureService.Entities;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.VisualBasic;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace AzureService
{
    [Route("")]
    [ApiController]
    public class AzureController : ControllerBase
    {

        // List<(string, string)> imagefiletypes = new List<(string, string)> {
        // (".png","89-50-4E-47"),
        // (".jpg","FF-D8-FF-E0-00-10-4A-46-49-46-00-01"), 
        // (".jpg","FF-D8-FF-DB"), 
        // (".jpeg", "FF-D8-FF-EE")};
        // List<(string, string)>  videofiletypes =new List<(string, string)> {(".mp4","66-74-79-70-69-73-6F-6D"),(".mp4","66-74-79-70-4D-53-4E-56") };
        List<string> imagefiletypes = new List<string> {".png", ".jpg", ".jpeg"};
        List<string> videofiletypes = new List<string> {".mp4"};

        string imageContainerName = "imageblobs";
        string videoContainerName = "videoblobs";
        
        private BlobServiceClient _blobServiceClient;

        public AzureController(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        [HttpGet("health")]
        public async Task<ActionResult> Get()
        {
            return Ok("Azure Service is running, Healthy" + DateTime.Now);
        }

        [HttpGet("{filename}")]
        public async Task<IResult> GetStream(string filename){
            Console.WriteLine("GetStream Startedc");
            try{
            string containerName = await ValidateFiletype(filename);
            if(containerName == string.Empty){
                return Results.BadRequest();
            }
            BlobContainerClient blobcontainer = _blobServiceClient.GetBlobContainerClient(containerName);
            BlobClient blob = blobcontainer.GetBlobClient(filename);
            // bool result = await blob.ExistsAsync();
            // if(!result){
            //     return Results.NotFound();
            // }
            Stream stream = await blob.OpenReadAsync();
            if(containerName == imageContainerName){
                Console.WriteLine("GetStream Ended in image");
                return Results.Stream(stream, $"image/png");
            }
            else if (containerName==videoContainerName){
                Console.WriteLine("GetStream Ended in video");
                return Results.Stream(stream, "video/mp4", enableRangeProcessing: true);
            }
            Console.WriteLine("GetStream Ended in else tag");
            return Results.BadRequest("Error getting stream");
            }
            catch(Exception ex){
                Console.WriteLine("GetStream Ended in error"+ex.Message);
                return Results.BadRequest("Error getting stream");
            }
           
        }

        [HttpDelete]
        public async Task<bool> Delete([FromForm] string filename)
        {   
            string containerName = await ValidateFiletype(filename);
            return await _blobServiceClient.GetBlobContainerClient(containerName).GetBlobClient(filename).DeleteIfExistsAsync();
        }
        /// <summary>
        /// Used for upload images and videos to blobstorage
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Upload(){
            try{
                Stream? Filestream = Request.Body;
                string? fileContentType = Request.ContentType;

                string boundary = HeaderUtilities.RemoveQuotes(MediaTypeHeaderValue.Parse(fileContentType).Boundary).Value;
                MultipartReader multipartReader = new MultipartReader(boundary, Filestream);
                MultipartSection section = await multipartReader.ReadNextSectionAsync();
                FileMultipartSection? file = section.AsFileSection();

                if(file is null){
                    return BadRequest("No file uploaded no file was sent");
                }
                
                string containerName = await ValidateFiletype(file.FileName);

                if(containerName == string.Empty){
                    return BadRequest("Invalid file type");
                }

                BlobContainerClient blobclient = await CheckIfContainerExists(containerName);
                string filename = Guid.NewGuid().ToString() + file.FileName;
                await blobclient.UploadBlobAsync(filename, file.FileStream);
                return Ok(filename);
            }
            catch(Exception e){
                return BadRequest(e.Message);
            }
            
        }
        /// <summary>
        /// Checks if the container exists and creates it if it does not
        /// </summary>
        /// <param name="containerName"></param>
        /// <returns>BlobContainerClient</returns>
        public async Task<BlobContainerClient> CheckIfContainerExists(string containerName)
        {
            try{
                BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();
                return containerClient;
            }
            catch(Exception e){
                throw new Exception(e.Message);
            }
        }
        
        /// <summary>
        /// Validates the file type (Should However also look at the bytes of the file to determine the file type)
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        private async Task<string> ValidateFiletype(string filename){
            try
            {
                var extention = Path.GetExtension(filename).ToLower();
                if(imagefiletypes.Contains(extention)){
                        return imageContainerName;
                }
                else if(videofiletypes.Contains(extention)){
                        return videoContainerName; 
                }
                else{
                    return string.Empty;
                }
           }
           catch(Exception)
           {
               throw new Exception("Error validating file type");
           }
        }
        //This method is used to validate the file type by checking the first few bytes of the file But does not work aneiirely correctly yet...?
        // private async Task<string> ValidateFiletype(FileMultipartSection file){
        //     BinaryReader binaryReader = new BinaryReader(file.FileStream);
        //     var extention =  Path.GetExtension(file.FileName).ToLower();
        //     // byte[] chkbytes  = binaryReader.ReadBytes(0x10);
        //     // string data_as_hex = BitConverter.ToString(chkbytes);
        //     // string startBytes = data_as_hex.Substring(0, 11);

        //     if(imagefiletypes.Contains((extention,startBytes))){
        //         return "imageBlobs";
        //    }
        //    else if(videofiletypes.Contains((extention,startBytes))){
        //         return "videoBlobs"; 
        //    }
        //    else return string.Empty;
        // }

        
    }
}
