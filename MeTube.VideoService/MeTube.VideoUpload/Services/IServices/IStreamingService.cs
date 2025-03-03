using System;

namespace MeTube.VideoUpload.Services.IServices;

public interface IStreamingService
{
    Task<Stream> stream(string filename);
}
