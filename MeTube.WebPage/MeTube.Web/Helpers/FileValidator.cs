using Microsoft.AspNetCore.Components.Forms;

namespace MeTube.Web.Helpers
{
    public class FileValidator : IFileValidator
    {
        private readonly long _maxVideoSize = 2000 * 1024 * 1024; // 2000MB
        private readonly long _maxImageSize = 150 * 1024 * 1024;  // 150MB

        public bool IsValidVideo(IBrowserFile file, out string errorMessage) => IsValidFile(file.Name, ".mp4", out errorMessage, _maxVideoSize, file.Size);
        
        public bool IsValidImage(IBrowserFile file, out string errorMessage) => IsValidFile(file.Name, ".png", out errorMessage, _maxImageSize, file.Size);
        
        public bool IsValidVideo(string filename, out string errorMessage) => IsValidFile(filename, ".mp4", out errorMessage, _maxVideoSize);
        
        public bool IsValidImage(string filename, out string errorMessage) => IsValidFile(filename, ".png", out errorMessage, _maxImageSize);
        

        private bool IsValidFile(string fileName, string extension, out string errorMessage, long maxSize, long fileSize = 0)
        {
            if (fileSize > maxSize)
            {
                errorMessage = "Video file is too large";
                return false;
            }

            if (Path.GetExtension(fileName).ToLowerInvariant() != extension)
            {
                errorMessage = "Only .MP4 videos allowed";
                return false;
            }

            errorMessage = "";
            return true;
        }

    }
}