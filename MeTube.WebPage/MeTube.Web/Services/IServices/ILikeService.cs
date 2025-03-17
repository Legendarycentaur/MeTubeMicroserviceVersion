using MeTube.Web.DTOs;
using MeTube.Web.Entities;

namespace MeTube.Web.Services.IServices
{
    public interface ILikeService
    {
        Task<VideoLikeDTO> GetLikesAsync(int videoId);
        Task<VideoLikeDTO?> ToggleLikeAsync(Like like);
        Task<VideoLikeDTO?> AddLikeAsAdminAsync(int videoId, string userEmail);
    }
}
