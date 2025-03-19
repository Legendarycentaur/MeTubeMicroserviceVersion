using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Route("")]
[ApiController]
public class CommentController : ControllerBase
{
    private readonly CommentsDbContext _context;
    public CommentController(CommentsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Comment>>> GetAllComments()
    {
        var comments = _context.Comments.ToList();
        return Ok(comments);
    }
    
    //TODO Change to CommentDTO
    [HttpGet("{commentId}")]
    public async Task<IActionResult> GetComment(int commentId)
    {
        var comment = _context.Comments.FirstOrDefault( c => c.Id == commentId);
        return Ok(comment);
    }
    [HttpGet("video/{videoId}/comments")]
    public async Task<IActionResult> GetCommentsForVideo(int videoId)
    {
        //var comments = await _context.Comments.Where(c => c.VideoId == videoId).Include(c=>c.User).ToListAsync();
        var comments = await _context.Comments.Select(c => new Comment
        {
            Id = c.Id,
            VideoId = c.VideoId,
            Content = c.Content,
            UserId = c.UserId,
            DateTime = c.DateTime
        }).Where(c=>c.VideoId == videoId).ToListAsync();
        return Ok(comments);
    }

    //TODO Change to CommentDTO
    [HttpPut("{commentId}")]
    public async Task<IActionResult> UpdateComment(int commentId, [FromBody] Comment commentDTO)
    {
        return Ok();
    }

    //TODO Change to CommentDTO
    [HttpPost("video/{videoId}/comments")]
    [Authorize]
    public async Task<IActionResult> SaveComment([FromBody] Comment comment)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId != null && comment.VideoId != null && (comment.Content != string.Empty))
        {
            comment.UserId = int.Parse(userId);
            try
            { 
                _context.Comments.Add(comment);
                _context.SaveChanges();
                return Ok();
            }
            catch
            {
                
            }
            
        }
        return BadRequest();

    }

    [HttpDelete("{commentId}")]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var commentToDelete = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId);
            if (commentToDelete != null && userId != null &&/* commenttodelete.userid == int.parse(userid) ||*/ User.IsInRole("admin"))
            {
                _context.Comments.Remove(commentToDelete);
                _context.SaveChanges();
                return Ok();
            }
            return NotFound();
        }
        catch
        {
            return StatusCode(500);
        }
        
    }
}