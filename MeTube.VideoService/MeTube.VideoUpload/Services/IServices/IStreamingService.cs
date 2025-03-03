using System;

namespace MeTube.VideoUpload.Services.IServices;

public interface IStreamingService
{
    Task<HttpResponseMessage> stream(string filename);
}
