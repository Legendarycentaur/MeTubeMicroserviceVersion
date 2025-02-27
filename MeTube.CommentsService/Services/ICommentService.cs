using AutoMapper.Configuration.Conventions;

public interface ICommentService
{
    Task<List<Comment>> GetCommentsAsync(int videoId);
    Task PostCommentAsync(int videoId, string comment);
    Task DeleteCommentAsync(int commentId);
}