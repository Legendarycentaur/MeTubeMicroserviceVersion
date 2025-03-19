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

        // 📌 GET: api/history - Hämta all historik
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<History>>> GetHistories(int userId)
        {
            try
            {
                List<History> userhistory = await _context.Histories.Where(x => x.UserId == userId).ToListAsync();
                if (userhistory.Count == 0) return NotFound("No Videos");
                return Ok(userhistory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Errror");
            }

        }

        // 📌 GET: api/history/{id} - Hämta en specifik historikpost

        [HttpGet("entry/{userId}/{videoId}")]
        public async Task<IActionResult> GetHistory(int userId, int videoId)
        {
            Console.WriteLine($"Attempting to find history for UserID: {userId} and VideoID: {videoId}");

            var history = await _context.Histories
                .FirstOrDefaultAsync(h => h.UserId == userId && h.VideoId == videoId);

            if (history == null)
            {
                Console.WriteLine($"No history found for UserID: {userId} and VideoID: {videoId}");
                return NotFound();
            }


            return Ok(history);
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok("Healthy");
        }


        // 📌 GET: api/history/{userId} - Hämta historik för en användare
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetHistoryByUser(int userId)
        {
            Console.WriteLine($"Received userId: {userId}"); // För debugging

            var history = await _context.Histories
                .Where(h => h.UserId == userId)
                .ToListAsync();

            if (history == null || history.Count == 0)
                return NotFound();

            return Ok(history);
        }


        [HttpPost]
        public async Task<ActionResult<History>> CreateHistory(History history)
        {
            _context.Histories.Add(history);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHistory), new { userId = history.UserId, videoId = history.VideoId }, history);

        }

        // 📌 DELETE: api/history/{id} - Ta bort en historikpost
        [HttpDelete("{userId}/{videoId}")]
        public async Task<IActionResult> DeleteHistory(int userId, int videoId)
        {
            var history = await _context.Histories
                .FirstOrDefaultAsync(h => h.UserId == userId && h.VideoId == videoId);

            if (history == null)
            {
                return NotFound();
            }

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
