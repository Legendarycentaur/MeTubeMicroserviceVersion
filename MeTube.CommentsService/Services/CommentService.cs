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

    public async Task PostCommentAsync(int videoId, string comment)
    {
        Comment commentEntity = Comment.Create(comment, videoId);

        await _restService.PostAsync($"/comment/video/{videoId}/comments", commentEntity);
    }

    public async Task DeleteCommentAsync(int commentId)
    {
        string getUrl = $"/comment/{commentId}";
        await _restService.DeleteAsync(getUrl);
    }
}