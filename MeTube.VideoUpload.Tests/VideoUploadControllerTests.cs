using FluentAssertions;
using MeTube.VideoUpload.Controllers;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using MeTube.VideoUpload.Services;
using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace MeTube.VideoUpload.Tests;

public class VideoUploadControllerTests
{
    private VideoUploadController _controller;

    public VideoUploadControllerTests()
    {
        Mock<UploadService> mockService = new Mock<UploadService>();
        _controller = new VideoUploadController(mockService.Object);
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
        string boundary = "--------------------------577957842818544278402434"; // Choose a unique boundary
        byte[] dummyBytes = { 0x00, 0x01, 0x02, 0x03, 0x04 };

        //Constructs the multipart request body
        string multipartData = $"--{boundary}\r\n" +
                            "Content-Disposition: form-data; name=\"file\"; filename=\"dummy.mp4\"\r\n" +
                            "Content-Type: application/octet-stream\r\n\r\n";

        byte[] headerBytes = System.Text.Encoding.UTF8.GetBytes(multipartData);
        byte[] footerBytes = System.Text.Encoding.UTF8.GetBytes($"\r\n--{boundary}--\r\n");

        MemoryStream stream = new MemoryStream();
        stream.Write(headerBytes, 0, headerBytes.Length);
        stream.Write(dummyBytes, 0, dummyBytes.Length);
        stream.Write(footerBytes, 0, footerBytes.Length);
        stream.Position = 0;

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = stream;
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };
        ActionResult result = await _controller.UploadVideo();
        OkObjectResult okObject = result as OkObjectResult;
        okObject.Should().BeOfType<OkObjectResult>();
        okObject.Value.Should().Be("file/s uploaded");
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
