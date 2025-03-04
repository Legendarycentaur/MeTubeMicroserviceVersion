using System;
using MeTube.VideoUpload.Services.IServices;

namespace MeTube.VideoUpload.Services;

public class StreamingService : IStreamingService
{
    IHttpClientFactory _httpClientfactory;
    public StreamingService(IHttpClientFactory httpClientfactory)
    {
        _httpClientfactory = httpClientfactory;
    }

    public async Task<Stream> stream(string filename)
    {
        Console.WriteLine("StreamingService Started");
        HttpClient _httpClient = _httpClientfactory.CreateClient("API");
        HttpResponseMessage streamResult = await _httpClient.GetAsync( $"api/azure/{filename}");
        Console.WriteLine(streamResult.StatusCode);
        if (streamResult.IsSuccessStatusCode)
        {
            Console.WriteLine("StreamingService Ended in success Status code");
            return await streamResult.Content.ReadAsStreamAsync();
        }
        Console.WriteLine("StreamingService Ended in error Status code");
        return null;
    }
}
