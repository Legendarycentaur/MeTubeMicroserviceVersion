using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AzureService.Entities;

namespace AzureService
{
    [Route("api/[controller]")]
    [ApiController]
    public class AzureController : ControllerBase
    {
        private readonly BlobServiceClient _blobServiceClient;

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

        public async Task<(string, string)> UploadBlobs(IFormFile videoFile, IFormFile imageFile)
        {
            await CheckIfContainerExists();

            // Video Blob Upload
            string videoContainerName = "videoblobs";
            BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(videoContainerName);
            string videoBlobName = Guid.NewGuid().ToString() + Path.GetExtension(videoFile.FileName);
            BlobClient blobClient = containerClient.GetBlobClient(videoBlobName);

            using (var stream = videoFile.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, true);
            }

            // Image Blob Upload
            string imageContainerName = "imageblobs";
            BlobContainerClient imageContainerClient = _blobServiceClient.GetBlobContainerClient(imageContainerName);
            string imageBlobName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            BlobClient imageBlobClient = imageContainerClient.GetBlobClient(imageBlobName);

            using (var imageStream = imageFile.OpenReadStream())
            {
                await imageBlobClient.UploadAsync(imageStream, true);
            }

            return (videoBlobName, imageBlobName);
        }

        public async Task CheckIfContainerExists()
        {
            var videoContainerName = "videoblobs";
            var imageContainerName = "imageblobs";

            var videoContainerClient = _blobServiceClient.GetBlobContainerClient(videoContainerName);
            var imageContainerClient = _blobServiceClient.GetBlobContainerClient(imageContainerName);

            await videoContainerClient.CreateIfNotExistsAsync();
            await imageContainerClient.CreateIfNotExistsAsync();
        }
    }
}
