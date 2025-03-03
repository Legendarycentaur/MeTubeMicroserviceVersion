using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CommentRepository : ICommentRepository
{
    private readonly CommentsDbContext _context;

    public CommentRepository(CommentsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Comment>> GetCommentsByVideoId(int videoId) =>
        await _context.Comments.Where(c => c.VideoId == videoId).ToListAsync();

    public async Task<Comment> GetCommentById(int id) =>
        await _context.Comments.FindAsync(id);

    public async Task<Comment> AddComment(Comment comment)
    {
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<Comment> UpdateComment(Comment comment)
    {
        _context.Comments.Update(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<bool> DeleteComment(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return false;

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }
}