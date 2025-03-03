using System;
using MeTube.VideoUpload.Services.IServices;

namespace MeTube.VideoUpload.Services;

public class StreamingService : IStreamingService
{
    HttpClient _httpClient;
    public StreamingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HttpResponseMessage> stream(string filename)
    {
        HttpResponseMessage streamResult = await _httpClient.GetAsync(Environment.GetEnvironmentVariable("AZURE_API") + $"/{filename}");
        if (streamResult.IsSuccessStatusCode)
        {
            return streamResult;
        }
        return null;
    }
}
