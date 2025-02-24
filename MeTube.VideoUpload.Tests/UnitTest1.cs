using FluentAssertions;
using MeTube.VideoUpload.Controllers;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
namespace MeTube.VideoUpload.Tests;

public class UnitTest1
{
    private readonly VideoUploadController _controller;

    public UnitTest1()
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
}
