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
    List<string> OtherContentTypes = new List<string> {"UserId", "GenreId", "description", "title"};

    public List<string> videoFilePaths {get; set;} = new List<string>();
    public List<string> imageFilePaths {get; set;} = new List<string>();
    public List<string> notuploadedFiles {get; set;} = new List<string>();

    public int UserId {get;set;} = 0;
    public int GenreId {get;set;} = 0;
    public string? Description {get;set;} = null;
    public string? Title {get;set;} = null;

    private HttpClient _httpClient;

    public UploadService(HttpClient httpClient){
        _httpClient = httpClient;
    }

/// <summary>
/// Used to Upload files to the server Request The request needs parameters "UserId" "GenreId" "Description" "Title" and the files to be uploaded in one stream. 
/// </summary>
/// <param name="filestream"></param>
/// <param name="fileboundary"></param>
/// <returns></returns>
    public async Task Upload(Stream filestream, string fileboundary){
        
            string? boundary = HeaderUtilities.RemoveQuotes(MediaTypeHeaderValue.Parse(fileboundary).Boundary).Value;
            var multipartReader = new MultipartReader(boundary, filestream);
            
            var section = await multipartReader.ReadNextSectionAsync();

            Console.WriteLine("Uploading files");

            while (section != null){
                var filesection = section.AsFileSection();
                if (filesection is not null) 
                {
                    var result = await SaveFile(filesection);
                }
                else
                {
                    var OtherContent = section.AsFormDataSection();
                    switch(OtherContent.Name.ToLower()){
                        case "userid":
                            UserId = int.Parse(OtherContent.GetValueAsync().Result.ToString());
                            break;
                        case "genreid":
                            GenreId = int.Parse(OtherContent.GetValueAsync().Result.ToString());
                            break;
                        case "description":
                            Description = OtherContent.GetValueAsync().Result.ToString();
                            break;
                        case "title":
                            Title = OtherContent.GetValueAsync().Result.ToString();
                            break;
                    }
                }
                
                section = await multipartReader.ReadNextSectionAsync();
            }

    }
/// <summary>
/// Used to save file or send over to azureblobstorage api
/// </summary>
/// <param name="filesection"></param>
/// <returns></returns>
    private async Task<long> SaveFile(FileMultipartSection filesection)
        {
            var extention  = Path.GetExtension(filesection.FileName).ToLower();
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

            //////////////////////////////////////////////this will have to change for blob storage upload. //////////////////////////////////////////////
            Directory.CreateDirectory(directoryName);
            var filepath = Path.Combine(directoryName, filesection.FileName);
            MultipartFormDataContent content = new MultipartFormDataContent();
            content.Add(new StreamContent(filesection.FileStream), "file", filesection.FileName);
            
            Console.WriteLine(Environment.GetEnvironmentVariable("AZURE_API"));
            var result = await _httpClient.PostAsync(Environment.GetEnvironmentVariable("AZURE_API"), content);

            filepaths.Add(result.Content.ReadAsStringAsync().Result);
            return filesection.FileStream.Length;
        }
}
