using Microsoft.AspNetCore.Components.Forms;

namespace MeTube.Web.Helpers
{
    public interface IFileValidator
    {
        bool IsValidImage(IBrowserFile file, out string errorMessage);
        bool IsValidVideo(IBrowserFile file, out string errorMessage);
        bool IsValidImage(string filename, out string errorMessage);
        bool IsValidVideo(string filename, out string errorMessage);
    }
}
