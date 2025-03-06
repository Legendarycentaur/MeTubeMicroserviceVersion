using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetCommentsByVideoId(int videoId);
    Task<Comment> GetCommentById(int id);
    Task<Comment> AddComment(Comment comment);
    Task<Comment> UpdateComment(Comment comment);
    Task<bool> DeleteComment(int id);
}