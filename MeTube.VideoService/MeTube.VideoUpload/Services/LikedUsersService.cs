using System.Text.Json;
using MeTube.VideoUpload.Entities;
using MeTube.VideoUpload.Services.IServices;

namespace Metube.videoService.MeTube.VideoUpload.Services
{
    public class LikedUsersService : ILikedUserService
    {
        private readonly HttpClient _httpClient;
        public LikedUsersService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        public async Task<BasicUser?> GetLikedUser(int userId)
        {

           var result = await _httpClient.GetAsync($"users/getbasicuser/{userId}");
            if(result.IsSuccessStatusCode)
            {
                var content = await result.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<BasicUser>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return user;
            }

            return null;
        }

    }
    
}