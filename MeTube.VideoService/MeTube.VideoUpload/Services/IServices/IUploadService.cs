using System;

namespace MeTube.VideoUpload.Services.IServices;

public interface IUploadService
{
    public List<string> videoFilePaths {get; set;} 
    public List<string> imageFilePaths {get; set;}
    public List<string> notuploadedFiles {get; set;}

    public int UserId {get; set;}
    public int GenreId {get; set;}
    public string? Description {get; set;}
    public string? Title {get; set;}
    Task Upload(Stream filestream, string fileboundary);
    
}
