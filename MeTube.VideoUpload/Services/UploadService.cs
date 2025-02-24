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

    public UploadService(){

    }

    public async Task<List<string>> UploadVideo(Stream filestream, string fileboundary)
    {
        string? boundary = HeaderUtilities.RemoveQuotes(MediaTypeHeaderValue.Parse(fileboundary).Boundary).Value;
            var multipartReader = new MultipartReader(boundary, filestream);
            var section = await multipartReader.ReadNextSectionAsync();

            List<string> filepaths = new List<string>();
            List<string> notuploadedFiles = new List<string>();

            while (section != null){
                var filesection = section.AsFileSection();
                if (filesection is not null) 
                {
                    var result = await Savefile(filesection, filepaths, notuploadedFiles);

                }
                section = await multipartReader.ReadNextSectionAsync();
            }

        return filepaths;
    }

    private async Task<long> Savefile(FileMultipartSection filesection, List<string> filepaths, List<string> notuploadedFiles)
        {
            var extention  = Path.GetExtension(filesection.FileName);
            if (extention != ".mp4")
            {
                notuploadedFiles.Add(filesection.FileName);
                return 0;
            }   
            Directory.CreateDirectory("Uploads");
            var filepath = Path.Combine("Uploads", filesection.FileName);
            await using var stream  = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.Read, 1024);
            await filesection.FileStream.CopyToAsync(stream);
            filepaths.Add(Path.Combine(Directory.GetCurrentDirectory(), "Uploads", filesection.FileName));
            return filesection.FileStream.Length;
        }
}
