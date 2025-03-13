using MeTube.Web.DTOs;
using MeTube.Web.Entities;
using MeTube.Web.Services.IServices;

namespace MeTube.Web.Services
{
    public class LikeService : ILikeService
    {

        private readonly IRestService _restService;

        public LikeService(IRestService restService)
        {
            _restService = restService;
        }
        public async Task<VideoLikeDTO> GetLikesAsync(int videoId)
        {
            return await _restService.GetAsync<VideoLikeDTO>($"videos/likes/{videoId}/likes");
        }

        public async Task<VideoLikeDTO?> ToggleLikeAsync(Like like)
        {
            string url = $"videos/likes/{like.VideoId}/toggle-like";
            var response = await _restService.PostAsync(url, like);
            return await response.Content.ReadFromJsonAsync<VideoLikeDTO>(); ;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="videoId"></param>
        /// <param name="userEmail"></param>
        /// <returns>Returns a HttpResponseMessage with a Statuscode</returns>
        public async Task<HttpResponseMessage> AddLikeAsAdminAsync(int videoId, string userEmail)
        {
             return await _restService.PostAsync<string>($"videos/likes/{videoId}/adminLike", userEmail);
        }
    }

    
}
