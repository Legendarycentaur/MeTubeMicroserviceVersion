using FluentAssertions;
using MeTube.VideoUpload.Controllers;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using MeTube.VideoUpload.Services.IServices;
using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace MeTube.VideoUpload.Tests;

public class VideoUploadControllerTests
{
    private VideoUploadController _controller;

    private readonly string boundary = "--------------------------577957842818544278402434";
    public VideoUploadControllerTests()
    {
        Mock<IUploadService> mockService = new Mock<IUploadService>();
        _controller = new VideoUploadController(mockService.Object);
    }

    private async Task<Stream> createMockFile(){

         // Choose a unique boundary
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
        return stream;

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
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile();
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo("1", "dummy", "1", "dummy");
        OkObjectResult okObject = result as OkObjectResult;
        okObject.Should().BeOfType<OkObjectResult>();
        okObject.Value.Should().Be("file/s uploaded");
    }

    

    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoUserId()
    {
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile();
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo( string.Empty, "dummy", "1", "dummy");
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No UserId given");
    }

    [Fact]
    public async Task UploadVideo_Invalid_mp4_Nodescription()
    {
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile();
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo( "1", string.Empty, "1", "dummy");
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No description given");
    }

    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoGenreId()
    {
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile();
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo( "1", "dummy", string.Empty, "dummy");
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No genreId given");
    }
    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoTitle()
    {
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile();
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo("1", "dummy", "1", string.Empty);
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No title given");
    }

    [Fact]
    public async Task UploadVideo_InvalidValid_Null()
    {
        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No file uploaded");

    }
}
