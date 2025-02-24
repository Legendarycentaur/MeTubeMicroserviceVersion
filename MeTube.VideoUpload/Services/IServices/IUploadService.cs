using System;

namespace MeTube.VideoUpload.Services.IServices;

public interface IUploadService
{
    Task<List<string>> UploadVideo(Stream filestream, string fileboundary);
    
}
