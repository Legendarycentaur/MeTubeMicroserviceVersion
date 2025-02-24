using System;
using MeTube.VideoUpload.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Net.Http.Headers;

namespace MeTube.VideoUpload.Services;

public class UploadService : IUploadService
{

    List<string> imagefiletypes = new List<string> {".png", ".jpg", ".jpeg"};
    List<string> videofiletypes = new List<string> {".mp4"};

    public List<string> videoFilePaths {get; set;} = new List<string>();
    public List<string> imageFilePaths {get; set;} = new List<string>();
    public List<string> notuploadedFiles {get; set;} = new List<string>();
    public UploadService(){

    }

    public async Task Upload(Stream? filestream, string? fileboundary)
    {
        string? boundary = HeaderUtilities.RemoveQuotes(MediaTypeHeaderValue.Parse(fileboundary).Boundary).Value;
            var multipartReader = new MultipartReader(boundary, filestream);
            var section = await multipartReader.ReadNextSectionAsync();


            

            while (section != null){
                var filesection = section.AsFileSection();
                if (filesection is not null) 
                {
                    var result = await SaveFile(filesection);

                }
                section = await multipartReader.ReadNextSectionAsync();
            }

    }

    private async Task<long> SaveFile(FileMultipartSection filesection)
        {
            var extention  = Path.GetExtension(filesection.FileName);
            string directoryName = "";
            List<string> filepaths = null;

            if (videofiletypes.Contains(extention))
            {
                directoryName = "VideoUploads";
                filepaths = videoFilePaths;
            }
            else if (imagefiletypes.Contains(extention))
            {
                directoryName = "ImageUploads";
                filepaths = imageFilePaths;
            }
            else{
                notuploadedFiles.Add(filesection.FileName);
                return 0;
            }

            //this will have to change for blob storage upload. 
            Directory.CreateDirectory(directoryName);
            var filepath = Path.Combine(directoryName, filesection.FileName);
            await using var stream  = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.Read, 1024);
            await filesection.FileStream.CopyToAsync(stream);

            filepaths.Add(Path.Combine(Directory.GetCurrentDirectory(), directoryName, filesection.FileName));
            return filesection.FileStream.Length;
        }
}
