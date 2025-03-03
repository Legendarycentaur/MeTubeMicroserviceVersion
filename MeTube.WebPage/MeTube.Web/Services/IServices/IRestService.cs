// using MeTube.Entity.DTOs;
using System.Threading.Tasks;

namespace MeTube.Web.Services.IServices
{
    public interface IRestService
    {
        Task<Stream> GetStreamAsync(string url);
        Task<T> GetAsync<T>(string url);
        //Task GetAsync(string url);
        Task<HttpResponseMessage> PostAsync<T>(string url, T data);
        Task<HttpResponseMessage> PutAsync<T>(string url, T data);
        Task DeleteAsync(string url);

        Task PostMultiPart(string url, HttpContent content);

        Task AddAuthentication(string Token);
        string GetImageUrl(string imagePath);
        // Task<bool> UpdateVideoMetadata(int videoId, UpdateVideoDTO updateDto);


    }
}

