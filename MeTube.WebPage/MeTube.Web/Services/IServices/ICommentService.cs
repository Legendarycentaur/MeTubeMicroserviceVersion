using MeTube.Web.Entities;

namespace MeTube.UI.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<Comment>> GetCommentsAsync(int videoId);
        Task PostCommentAsync(int videoId,int userId, string comment);
        Task DeleteCommentAsync(int commentId);
    }
}
