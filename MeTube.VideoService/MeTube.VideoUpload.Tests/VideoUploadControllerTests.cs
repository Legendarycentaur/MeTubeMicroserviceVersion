using FluentAssertions;
using MeTube.VideoUpload.Controllers;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using MeTube.VideoUpload.Services.IServices;
using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using MeTube.UserService.Data;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using Xunit.Abstractions;
using MeTube.VideoUpload.Services;
using MeTube.VideoUpload.Entities;
using AutoMapper;

namespace MeTube.VideoUpload.Tests;

public class VideoUploadControllerTests
{
    private VideoUploadController _controller;
    private Mock<ApplicationDbContext> _mockdb;
    private readonly Mock<DbSet<Video>> _mockSet;

    private readonly Mock<IMapper> _mockMapper;
    private Mock<IUploadService> _mockService;

    private Mock<IStreamingService> _mockstreamingService;

    private readonly string boundary = "--------------------------577957842818544278402434";
    public VideoUploadControllerTests()
    {

        _mockSet = new Mock<DbSet<Video>>();
        var _mockdbcontextoptions = new DbContextOptions<ApplicationDbContext>();
        _mockdb = new Mock<ApplicationDbContext>(_mockdbcontextoptions);
        
        _mockService = new Mock<IUploadService>();

         _mockMapper = new Mock<IMapper>();
        _mockstreamingService = new Mock<IStreamingService>();
         
        _controller = new VideoUploadController(_mockService.Object, _mockdb.Object, _mockMapper.Object, _mockstreamingService.Object);

        // _mockdb.Setup(x => x.Videos).Returns(_mockSet.Object);

        

    }
/// <summary>
/// Creates a mock file for testing
/// </summary>
/// <param name="videofilename">Filename with .mp4</param>
/// <param name="imageFilename">Image file .png or something </param>
/// <param name="userId">ex 1</param>
/// <param name="genreId">ex. 1</param>
/// <param name="description"> dummy</param>
/// <param name="title">dummytitle</param>
/// <returns></returns>
    private async Task<Stream> createMockFile(string videofilename, string imageFilename, int userId, int genreId, string description, string? title)
    {
        //Choose a unique boundary
        byte[] dummyBytes1 = { 0x00, 0x01, 0x02, 0x03, 0x04 };
        byte[] dummyBytes2 = { 0x05, 0x06, 0x07, 0x08, 0x09 };

        //Constructs the multipart request body for the first file
        string multipartData1 = $"--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"file\"; filename=\"{videofilename}\"\r\n" +
                            "Content-Type: application/octet-stream\r\n\r\n";

        //Constructs the multipart request body for the second file
        string multipartData2 = $"\r\n--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"file\"; filename=\"{imageFilename}\"\r\n" +
                            "Content-Type: application/octet-stream\r\n\r\n";

        //Constructs the multipart request body for the additional fields
        string multipartData3 = $"\r\n--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"UserId\"\r\n\r\n{userId}\r\n" +
                            $"--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"GenreId\"\r\n\r\n{genreId}\r\n" +
                            $"--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"Description\"\r\n\r\n{description}\r\n" +
                            $"--{boundary}\r\n" +
                            $"Content-Disposition: form-data; name=\"Title\"\r\n\r\n{title}\r\n";

        byte[] headerBytes1 = System.Text.Encoding.UTF8.GetBytes(multipartData1);
        byte[] headerBytes2 = System.Text.Encoding.UTF8.GetBytes(multipartData2);
        byte[] headerBytes3 = System.Text.Encoding.UTF8.GetBytes(multipartData3);
        byte[] footerBytes = System.Text.Encoding.UTF8.GetBytes($"\r\n--{boundary}--\r\n");

        MemoryStream stream = new MemoryStream();
        stream.Write(headerBytes1, 0, headerBytes1.Length);
        stream.Write(dummyBytes1, 0, dummyBytes1.Length);
        stream.Write(headerBytes2, 0, headerBytes2.Length);
        stream.Write(dummyBytes2, 0, dummyBytes2.Length);
        stream.Write(headerBytes3, 0, headerBytes3.Length);
        stream.Write(footerBytes, 0, footerBytes.Length);
        stream.Position = 0;
        return stream;
    }
    /// <summary>
    /// Creates a mock video stream for testing
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="fileSizeInBytes"></param>
    /// <returns></returns>
    private Stream CreateMockVideoStream(string fileName, long fileSizeInBytes)
{
    // Create a memory stream to simulate a video file
    var stream = new MemoryStream();

    // Write dummy data to the stream to simulate the file content
    byte[] dummyData = new byte[fileSizeInBytes];
    new Random().NextBytes(dummyData); // Fill the array with random bytes
    stream.Write(dummyData, 0, dummyData.Length);

    // Reset the stream position to the beginning
    stream.Position = 0;

    return stream;
}


    /////////////////////////////////////////////////////////UploadVideo/////////////////////////////////////////////////////////////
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
        _mockService.Setup(x => x.Upload(It.IsAny<Stream>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        _mockService.Setup(x=>x.videoFilePaths).Returns(new List<string>{"dummy1.mp4"});
        _mockService.Setup(x=>x.imageFilePaths).Returns(new List<string>{"dummy2.png"});
        _mockService.Setup(x=>x.UserId).Returns(1);
        _mockService.Setup(x=>x.GenreId).Returns(1);
        _mockService.Setup(x=>x.Description).Returns("dummyDescription");
        _mockService.Setup(x=>x.Title).Returns("dummy");
        _mockService.Setup(x=>x.notuploadedFiles).Returns(new List<string>());

        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile("dummy1.mp4","dummy2.png", 1, 1, "dummyDescription", "dummy");
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo();
        OkObjectResult okObject = result as OkObjectResult;
        okObject.Should().BeOfType<OkObjectResult>();
        okObject.Value.Should().BeOfType<List<string>>();
        List<string> resultValue =  (List<string>)okObject.Value;
        resultValue.Should().Contain("dummy1.mp4").And.Contain("dummy2.png");
    }

    

    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoUserId()
    {
        _mockService.Setup(x => x.Upload(It.IsAny<Stream>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        _mockService.Setup(x=>x.videoFilePaths).Returns(new List<string>{"dummy1.mp4"});
        _mockService.Setup(x=>x.imageFilePaths).Returns(new List<string>{"dummy2.png"});
        _mockService.Setup(x=>x.UserId).Returns(0);
        _mockService.Setup(x=>x.GenreId).Returns(1);
        _mockService.Setup(x=>x.Description).Returns("dummyDescription");
        _mockService.Setup(x=>x.Title).Returns("dummy");
        _mockService.Setup(x=>x.notuploadedFiles).Returns(new List<string>());
        
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile("dummy1.mp4","dummy2.png", 0, 1, "dummyDescription", "dummy");
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No UserId given");
    }

    [Fact]
    public async Task UploadVideo_Invalid_mp4_Nodescription()
    {
        _mockService.Setup(x => x.Upload(It.IsAny<Stream>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        _mockService.Setup(x=>x.videoFilePaths).Returns(new List<string>{"dummy1.mp4"});
        _mockService.Setup(x=>x.imageFilePaths).Returns(new List<string>{"dummy2.png"});
        _mockService.Setup(x=>x.UserId).Returns(1);
        _mockService.Setup(x=>x.GenreId).Returns(1);
        _mockService.Setup(x=>x.Description).Returns(string.Empty);
        _mockService.Setup(x=>x.Title).Returns("dummy");
        _mockService.Setup(x=>x.notuploadedFiles).Returns(new List<string>());
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile("dummy1.mp4","dummy2.png", 1, 1, string.Empty, "dummy");
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No Description given");
    }

    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoGenreId()
    {
        _mockService.Setup(x => x.Upload(It.IsAny<Stream>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        _mockService.Setup(x=>x.videoFilePaths).Returns(new List<string>{"dummy1.mp4"});
        _mockService.Setup(x=>x.imageFilePaths).Returns(new List<string>{"dummy2.png"});
        _mockService.Setup(x=>x.UserId).Returns(1);
        _mockService.Setup(x=>x.GenreId).Returns(0);
        _mockService.Setup(x=>x.Description).Returns("dummyDescription");
        _mockService.Setup(x=>x.Title).Returns("dummy");
        _mockService.Setup(x=>x.notuploadedFiles).Returns(new List<string>());
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile("dummy1.mp4","dummy2.png", 1, 0,"dummy", "dummy");
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo( );
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No GenreId given");
    }
    [Fact]
    public async Task UploadVideo_Invalid_mp4_NoTitle()
    {
        _mockService.Setup(x => x.Upload(It.IsAny<Stream>(), It.IsAny<string>())).Returns(Task.CompletedTask);
        _mockService.Setup(x=>x.videoFilePaths).Returns(new List<string>{"dummy1.mp4"});
        _mockService.Setup(x=>x.imageFilePaths).Returns(new List<string>{"dummy2.png"});
        _mockService.Setup(x=>x.UserId).Returns(1);
        _mockService.Setup(x=>x.GenreId).Returns(1);
        _mockService.Setup(x=>x.Description).Returns("dummyDescription");
        _mockService.Setup(x=>x.Title).Returns(string.Empty);
        _mockService.Setup(x=>x.notuploadedFiles).Returns(new List<string>());
        //Mockfile
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body =  await createMockFile("dummy1.mp4","dummy2.png", 1, 1, "dummy", string.Empty);
        httpContext.Request.ContentType = $"multipart/form-data; boundary={boundary}";
        _controller.ControllerContext = new ControllerContext()
        {
            HttpContext = httpContext
        };

        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No Title given");
    }

    [Fact]
    public async Task UploadVideo_InvalidValid_Null()
    {
        ActionResult result = await _controller.UploadVideo();
        BadRequestObjectResult okObject = result as BadRequestObjectResult;
        okObject.Should().BeOfType<BadRequestObjectResult>();
        okObject.Value.Should().Be("No file uploaded");

    }

    /////////////////////////////////////////////////////////GetVideo by id/////////////////////////////////////////////////////////////
    
    [Fact]
    public async void GetVideoById_correctIdReturnsVideo()
    {
        //setup
        var mockVideo = new Video{Id = 1, Title = "dummy", Description = "dummy", GenreId = 1, UserId = 1, VideoPath = "dummy.mp4", ImagePath = "dummy.png"};
        var recievedVideoDto = new VideoDataDTO{Id = 1, Title = "dummy", Description = "dummy", GenreId = 1, UserId = 1};
        _mockdb.Setup(x=>x.Videos.FindAsync(1)).ReturnsAsync(mockVideo);
        _mockMapper.Setup(x=>x.Map<VideoDataDTO>(mockVideo)).Returns(recievedVideoDto);
        _mockstreamingService.Setup(x=>x.stream("dummy.mp4")).Returns(Task.FromResult(CreateMockVideoStream("dummy.mp4", 100000)));
        //act
        IResult result = await _controller.GetVideoStream(1);

        //result
        result.Should().BeOfType<FileStreamHttpResult>();
        
    }


    [Fact]
    public async void GetVideoById_correctId_ReturnsVideoNotFound()
    {
        //setup
        _mockdb.Setup(x=>x.Videos.FindAsync(1)).ReturnsAsync((Video)null);
        
        //act
        IResult result = await _controller.GetVideoStream(1);
        
        //result
        result.Should().BeOfType<NotFound<string>>();
       var recivedresult = result as NotFound<string>;
       recivedresult.StatusCode.Should().Be(404);
       recivedresult.Value.Should().Be("Video Specified Not found");
        
    }


    /////////////////////////////////////////////////////////GetAllVideos///////////////////////////////////////////////////////////////
    ///Probbaly not needed uses just the dbcontext and gets data from database and returns it. 

    
    
    /////////////////////////////////////////////////////////Delete Video by id/////////////////////////////////////////////////////////
    ///Probbaly not needed uses just the dbcontext and gets data from database to delete it.


    /////////////////////////////////////////////////////////UpdateVideo///////////////////////////////////////////////////////////////
    [Fact]
    public async void UpdateVideoById_correctIdReturnsSuccess()
    {
        //setup
        var mockVideo = new Video{Id = 1, Title = "dummy", Description = "dummy", GenreId = 1, UserId = 1, VideoPath = "dummy.mp4", ImagePath = "dummy.png"};
        _mockdb.Setup(x=>x.Videos.FindAsync(1)).ReturnsAsync(mockVideo);
        var updatedMockVideo = new VideoDataDTO{Id = 1, Title = "Hej", Description = "dummy dumdum", GenreId = 1, UserId = 1};

        _mockMapper.Setup(x=>x.Map<Video>(updatedMockVideo)).Returns(new Video{Id = 1, Title = "Hej", Description = "dummy dumdum", GenreId = 1, UserId = 1});
        //act
        ActionResult result = await _controller.UpdateVideo(updatedMockVideo);

        //result
        OkObjectResult okObject = result as OkObjectResult;
        okObject.Should().BeOfType<OkObjectResult>();
        Console.WriteLine(okObject.Value);
        okObject.Value.Should().Be("Video updated");
    }


    [Fact]
    public async void UpdateVideoById_InValidId_WithCorrectInputVideo_ReturnsVideoNotFound()
    {
        //setup
        var updatedMockVideo = new VideoDataDTO{Id = 1, Title = "Hej", Description = "dummy dumdum", GenreId = 1, UserId = 1};
        _mockMapper.Setup(x=>x.Map<Video>(updatedMockVideo)).Returns(new Video{Id = 1, Title = "Hej", Description = "dummy dumdum", GenreId = 1, UserId = 1});

        _mockdb.Setup(x=>x.Videos.FindAsync(1)).ReturnsAsync((Video)null);
        
        //act
        ActionResult result = await _controller.UpdateVideo(updatedMockVideo);

        //result
        NotFoundObjectResult notFoundObject = result as NotFoundObjectResult;
        notFoundObject.Should().BeOfType<NotFoundObjectResult>();
        notFoundObject.Value.Should().Be("Video not found");
    }
    [Fact]
    public async void UpdateVideoById_InvalidInputVideo_ReturnsNo_valid_video_data_recieved()
    {
        //setup
        var updatedMockVideo = new VideoDataDTO();
        _mockMapper.Setup(x=>x.Map<Video>(updatedMockVideo)).Returns((Video)null);

        _mockdb.Setup(x=>x.Videos.FindAsync(1)).ReturnsAsync((Video)null);
        
        //act
        ActionResult result = await _controller.UpdateVideo(null);

        //result
        BadRequestObjectResult badRequestObject = result as BadRequestObjectResult;
        badRequestObject.Should().BeOfType<BadRequestObjectResult>();
        badRequestObject.Value.Should().Be("No valid video data recieved");
    }

}
