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

        //POST: history/add - Lägger till en ny post i historiken
        [HttpPost("add")]
        public async Task<ActionResult> CreateHistory([FromBody] History history)
        {
            if (history == null)
                return BadRequest("Invalid history data");

            _context.Histories.Add(history);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHistories), new { userId = history.UserId }, history.VideoId);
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
