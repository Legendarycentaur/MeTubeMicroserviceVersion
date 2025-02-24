
using FluentAssertions;
using MeTube.VideoUpload.Controllers;
using System.IO;
using Microsoft.AspNetCore.Mvc;
namespace MeTube.VideoUpload.Tests;

public class VideoUploadControllerTests
{
    private VideoUploadController _controller;

    public VideoUploadControllerTests()
    {
        _controller = new VideoUploadController();
    }
    [Fact]
    public async Task HealthTest_Valid()
    {
        ActionResult result = await _controller.HealthCheck();
        OkObjectResult okResult  = result as OkObjectResult;
        okResult.Should().BeOfType<OkObjectResult>();
        okResult.Value.Should().Be("Healthy");
    }
    [Fact]
    public async Task UploadVideo_Valid_mp4()
    {
        //Mockfile
        var stream = new FileStream(Path.Combine(Directory.GetCurrentDirectory(), "../../..", "dummy.mp4") , FileMode.Open);
        
        // IFormFile formfile = new FormFile(stream, stream.Position, stream.Length, "Data", "dummy.mp4");
         this._controller.Request.Body = stream;
         this._controller.Request.ContentType = "multipart/form-data; boundary=----WebKitFormBoundary7MA4YWxkTrZu0gW";
        ActionResult result = await _controller.UploadVideo();
        OkObjectResult okObject = result as OkObjectResult;
        okObject.Should().BeOfType<OkObjectResult>();
        okObject.Value.Should().Be("Video Uploaded");

    }
    [Fact]
    public async Task UploadVideo_InvalidValid_Null()
    {
        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("File is null");

    }
}
