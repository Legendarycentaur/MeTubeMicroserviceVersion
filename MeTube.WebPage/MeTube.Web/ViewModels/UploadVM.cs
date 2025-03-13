using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using MeTube.Web.Services.IServices;
using MeTube.Web.Entities;
using MeTube.Web.Helpers;
using MeTube.Web.Services;
using System.Security.Claims;


namespace MeTube.Web.ViewModels
{
    public class UploadVM
    {
        private readonly IRestService _restService;
        private readonly IFileValidator _fileValidator;
        private readonly CustomAuthenticationService _customAuthenticationService;
   
        public UploadVM(IRestService restService, CustomAuthenticationService customAuthenticationService, IFileValidator fileValidator)
        {
            _restService = restService;
            _customAuthenticationService = customAuthenticationService;
            _fileValidator = fileValidator;
        }

        public IBrowserFile? VideoFile { get; set; } 
        public IBrowserFile? ImageFile { get; set; }
        public string VideoFileName => VideoFile?.Name ?? string.Empty; 
        public string ImageFileName => ImageFile?.Name ?? string.Empty; 

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int GenreId { get; set; }
        public List<Genre> Genres { get; set; } = new(); 
        public string UserId { get; private set; } = string.Empty;
        public string UploadMessage { get; set; } = string.Empty;
        public bool IsUploadSuccess { get; set; } = false;

        public bool IsFormValid =>
            VideoFile != null &&
            ImageFile != null &&
            !string.IsNullOrWhiteSpace(Title) &&
            !string.IsNullOrWhiteSpace(Description) &&
            GenreId > 0;

        public async Task LoadGenresAsync()
        {
            Genres = await _restService.GetAsync<List<Genre>>("genres/");
        }

        public async Task LoadUserAsync()
        {
            var user = _customAuthenticationService.CurrentUser;
            if (user.Identity is { IsAuthenticated: true })
            {                
                UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
            }
        }


        public void HandleVideoFileSelected(InputFileChangeEventArgs e)
        {
            var file = e.File;
            string errorMessage;

            // Validate the selected video file
            if (!_fileValidator.IsValidVideo(file, out errorMessage))
            {
                VideoFile = null; // Clear file if invalid
                UploadMessage = errorMessage;
            }
            else
            {
                VideoFile = file; // Store valid file
                UploadMessage = errorMessage;
            }
        }

        public void HandleImageFileSelected(InputFileChangeEventArgs e)
        {
            var file = e.File;
            string errorMessage;

            // Validate the selected image file
            if (!_fileValidator.IsValidImage(file, out errorMessage))
            {
                UploadMessage = errorMessage;
                ImageFile = null;
            }
            else
            {
                UploadMessage = errorMessage;
                ImageFile = file;
            }
        }

        

        public async Task UploadVideo()
        {
            // Ensure all required fields are filled before uploading
            if (!IsFormValid)
            {
                UploadMessage = "Please fill in all fields before uploading.";
                IsUploadSuccess = false;
                return;
            }

            // load user 
            await LoadUserAsync();

            try
            {

                using var content = new MultipartFormDataContent();

                // Prepare and add video content
                var videoStream = await GetSeekableStream(VideoFile);
                var videoContent = new StreamContent(videoStream);
                videoContent.Headers.ContentType = new MediaTypeHeaderValue(VideoFile.ContentType);
                content.Add(videoContent, "videoFile", VideoFile.Name);

                // Prepare and add image content
                var imageStream = await GetSeekableStream(ImageFile);
                var imageContent = new StreamContent(imageStream);
                imageContent.Headers.ContentType = new MediaTypeHeaderValue(ImageFile.ContentType);
                content.Add(imageContent, "imageFile", ImageFile.Name);

                // Add the metadata
                content.Add(new StringContent(Title), "title");
                content.Add(new StringContent(Description), "description");
                content.Add(new StringContent(GenreId.ToString()), "genreId");
                content.Add(new StringContent(UserId), "userId");

                // Send the multipart form data request
                await _restService.PostMultiPart("videos/", content);

                UploadMessage = "Video uploaded successfully!";
                IsUploadSuccess = true;
            }
            catch (HttpRequestException ex)
            {
                UploadMessage = $"Upload failed: {ex.Message}";
                IsUploadSuccess = false;
            }
            catch (Exception ex)
            {
                UploadMessage = $"Error: {ex.Message}";
                IsUploadSuccess = false;
            }
        }
        

        public async Task<MemoryStream> GetSeekableStream(IBrowserFile file)
        {
            var memoryStream = new MemoryStream();
            // Copy file stream to a memory stream for seekable access
            using (var stream = file.OpenReadStream(maxAllowedSize: long.MaxValue))
            {
                await stream.CopyToAsync(memoryStream); // Copy content
            }
            memoryStream.Position = 0; // Reset position
            return memoryStream;
        }

        
    }
}
