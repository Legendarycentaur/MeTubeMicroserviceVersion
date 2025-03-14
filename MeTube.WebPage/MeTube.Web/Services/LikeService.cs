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
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<VideoLikeDTO>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="videoId"></param>
        /// <param name="userEmail"></param>
        /// <returns>Returns a HttpResponseMessage with a Statuscode</returns>
        public async Task<VideoLikeDTO?> AddLikeAsAdminAsync(int videoId, string userEmail)
        {
            int userid = await _restService.GetAsync<int>($"users/GetUserIdOnEmail/{userEmail}");
            if (userid != default)
            {
               var result = await ToggleLikeAsync(new Like(userid, videoId));
               if (result != null)
               {
                   return result;
               }
            }
            return null;
        }
    }

    
}
