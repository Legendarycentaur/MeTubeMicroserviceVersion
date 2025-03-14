using AutoMapper.Configuration.Conventions;
using MeTube.Web.Entities;

namespace MeTube.UI.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<Comment>> GetCommentsAsync(int videoId);
        Task PostCommentAsync(int videoId, string comment);
        Task DeleteCommentAsync(int commentId);
    }
}
