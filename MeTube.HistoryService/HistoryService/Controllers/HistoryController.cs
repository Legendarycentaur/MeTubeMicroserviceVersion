using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HistoryService.Data;
using HistoryService.Entities;

namespace HistoryService.Controllers
{
    [Route("")]
    [ApiController]
    public class HistoryController : ControllerBase
    {
        private readonly HistoryDbContext _context;

        public HistoryController(HistoryDbContext context)
        {
            _context = context;
        }

        // GET: history/{userId} - Hämtar alla videoIds för en användares historik
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<int>>> GetHistories(int userId)
        {
            try
            {
                List<int> videoIds = await _context.Histories
                    .Where(x => x.UserId == userId)
                    .Select(x => x.VideoId)
                    .ToListAsync();

                if (!videoIds.Any()) return NotFound("No Videos found for this user");

                return Ok(videoIds);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error : {ex.Message}");
            }
        }

        // GET: history/all - Hämtar alla videoIds, userIds och datum från historiken
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllHistories()
    {
        try
        {
            var histories = await _context.Histories
                .Select(x => new 
                { 
                    VideoId = x.VideoId, 
                    UserId = x.UserId, 
                    DateTime = x.DateTime, 
                    Duration = x.Duration
                })
                .ToListAsync();

            if (!histories.Any()) return NotFound("No Histories found");

            return Ok(histories);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal Server Error: {ex.Message}");
        }
    }

        [HttpPost("add")]
        public async Task<IActionResult> SaveHistory([FromBody] History history)
        {
            try
            {
                History? doesHistoryExist =
                    await _context.Histories.FirstOrDefaultAsync(x =>
                        x.UserId == history.UserId && x.VideoId == history.VideoId);

                if (doesHistoryExist != null)
                {
                    doesHistoryExist.DateTime = history.DateTime;
                    doesHistoryExist.Duration = history.Duration;
                    _context.Update(doesHistoryExist);
                }
                else
                {
                    _context.Histories.Add(history);
                }
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

      

        // DELETE: history/{userId}/{videoId} - Tar bort en video från historiken
        [HttpDelete("{userId}/{videoId}")]
        public async Task<IActionResult> DeleteHistory(int userId, int videoId)
        {
            var history = await _context.Histories
                .FirstOrDefaultAsync(h => h.UserId == userId && h.VideoId == videoId);

            if (history == null)
                return NotFound("Video not found");

            _context.Histories.Remove(history);
            await _context.SaveChangesAsync();
            return NoContent();
        }

      // GET: history/check/health
        [HttpGet("check/health")]
        public IActionResult Health()
        {
            return Ok("Service is running");
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> ClearHistoryForUser([FromQuery] int userId)
        {
            try
            {
                List<History> history = await _context.Histories.Where(x => x.UserId == userId).ToListAsync();
                foreach (var item in history)
                {
                    _context.Histories.Remove(item);
                }
                await _context.SaveChangesAsync();

                return Ok("History Cleared");
            }
            catch (Exception e)
            {
                return StatusCode(500, "Internal Server Error");
            }
        }

    }
}
