using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AzureService.Entities;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.VisualBasic;

namespace AzureService
{
    [Route("[controller]")]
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
        
        private BlobServiceClient _blobServiceClient;

        public AzureController(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }


        public async Task<bool> DeleteBlobs(Video video)
        {

            string imageContainerName = "imageblobs";
            string videoContainerName = "videoblobs";

            string imageBlobName = video.ImagePath;
            string videoBlobName = video.VideoPath;

            BlobContainerClient imageContainerClient = _blobServiceClient.GetBlobContainerClient(imageContainerName);
            BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(videoContainerName);

            bool imageResult = false;
            bool videoResult = false;

            if (!string.IsNullOrEmpty(videoBlobName) && !string.IsNullOrEmpty(imageBlobName))
            {
                BlobClient imageBlobClient = imageContainerClient.GetBlobClient(imageBlobName);
                BlobClient videoblobClient = containerClient.GetBlobClient(videoBlobName);

                imageResult = await imageBlobClient.DeleteIfExistsAsync();
                videoResult = await videoblobClient.DeleteIfExistsAsync();
            }

            if (imageResult && videoResult) return true;

            return false;
        }

        [HttpPost]
        public async Task<ActionResult> Upload(){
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

        // private async Task<string> DetermineFileType(FileMultipartSection file){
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
        private async Task<string> ValidateFiletype(string filename){

           var extention = Path.GetExtension(filename).ToLower();
           if(imagefiletypes.Contains(extention)){
                return "imageblobs";
           }
           else if(videofiletypes.Contains(extention)){
                return "videoblobs"; 
           }
           else{
               return string.Empty;
           }
        }

        public async Task<BlobContainerClient> CheckIfContainerExists(string containerName)
        {

            BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();
            return containerClient;
        }
    }
}
