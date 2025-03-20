using MeTube.Web.Entities;
using MeTube.UI.Services.Interfaces;
using MeTube.Web.Services.IServices;

namespace MeTube.UI.Services
{
    public class CommentService : ICommentService
    {
        private readonly IRestService _restService;

        public CommentService(IRestService restService)
        {
            _restService = restService;
        }
        public async Task<List<Comment>> GetCommentsAsync(int videoId)
        {
            return await _restService.GetAsync<List<Comment>>($"comment/video/{videoId}/comments");
        }

        public async Task PostCommentAsync(int videoId,int userId, string comment)
        {
            Comment commentEntity = Comment.Create(comment, videoId, userId);

            await _restService.PostAsync($"comment/video/{videoId}/comments", commentEntity);
        }

        public async Task DeleteCommentAsync(int commentId)
        {
            string getUrl = $"comment/{commentId}";
            await _restService.DeleteAsync(getUrl);
        }
    }
}
