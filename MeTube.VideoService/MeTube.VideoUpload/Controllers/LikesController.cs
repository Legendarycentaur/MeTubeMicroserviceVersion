using MeTube.UserService.Data;
using MeTube.VideoUpload.DTOs;
using MeTube.VideoUpload.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Security.Claims;

namespace MeTube.VideoUpload.Controllers
{
    [Route("/likes")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LikesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves the like count for a video and checks if the current user has liked it.
        /// If the user is an admin, it also returns a list of users who liked the video.
        /// </summary>
        /// <param name="videoId">The ID of the video.</param>
        /// <returns>Like count, like status for the user, and optionally a list of users who liked the video.</returns>
        [HttpGet("{videoId}/likes")]
        public async Task<IActionResult> GetVideoLikes(int videoId, string userId)
        {
            // var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var likeCount = await _context.Likes.CountAsync(l => l.VideoId == videoId);
            bool isLiked = false;

            if (!string.IsNullOrEmpty(userId))
            {
                if (!int.TryParse(userId, out int parsedUserId))
                    return Unauthorized("Invalid user ID");
                isLiked = await _context.Likes.AnyAsync(l => l.VideoId == videoId && l.UserId == parsedUserId);
            }
            try {
                // if ( User.IsInRole("admin"))
                // {
                //     var Likes = await _context.Likes.Where(l=>l.VideoId == videoId).Include(l => l.User).ToListAsync();

                //     List<LikeUserDto> usersWhoLiked = new List<LikeUserDto>(); // (email, userId)

                //     Likes.ForEach(l => usersWhoLiked.Add(new LikeUserDto(l.User.Email,l.UserId)));

                //     return Ok(new VideoLikeDTO
                //     {
                //         LikeCount = likeCount,
                //         IsLiked = isLiked,
                //         LikedUsers = usersWhoLiked
                //     });
                // }
            }
            catch
            {

            }

            return Ok(new VideoLikeDTO
            {
                LikeCount = likeCount,
                IsLiked = isLiked
            });
        }

        /// <summary>
        /// Toggles the like status for a video. If the user has already liked it, the like is removed.
        /// Otherwise, a new like is added.
        /// </summary>
        /// <param name="videoId">The ID of the video.</param>
        /// <param name="RecieveduserId">Optional: The ID of the user liking the video (used for admin actions).</param>
        /// <returns>Updated like count and like status.</returns>
        [HttpPost("{videoId}/toggle-like")]
        [Authorize]
        public async Task<IActionResult> ToggleLike(int videoId,[FromBody] string? RecieveduserId)
        {
            string? userId = null;
            if (string.IsNullOrEmpty(RecieveduserId))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            else
            {
                userId = RecieveduserId;
            }
            if (!int.TryParse(userId, out int parsedUserId))
                return Unauthorized("Invalid user ID");

            var existingLike = await _context.Likes.FirstOrDefaultAsync(l => l.VideoId == videoId && l.UserId == parsedUserId);
            bool isNowLiked;

            if (existingLike != null)
            {
                _context.Likes.Remove(existingLike);
                isNowLiked = false;
            }
            else
            {
                _context.Likes.Add(new Like
                {
                    UserId = parsedUserId,
                    VideoId = videoId,
                    DateTime = DateTime.UtcNow
                });
                isNowLiked = true;
            }

            await _context.SaveChangesAsync();

            int updatedLikeCount = await _context.Likes.CountAsync(l => l.VideoId == videoId);

            return Ok(new VideoLikeDTO
            {
                LikeCount = updatedLikeCount,
                IsLiked = isNowLiked
            });
        }


        /// <summary>
        /// Allows an admin to add a like on behalf of another user.
        /// </summary>
        /// <param name="videoId">The ID of the video to be liked.</param>
        /// <param name="userEmail">The email of the user receiving the like.</param>
        /// <returns>Success or error message.</returns>
        [HttpPost("{videoId}/adminLike")]
        [Authorize(Roles="admin")]

        public async Task<IActionResult> AddLikeForUser(int videoId, [FromBody]string userEmail)
        {
            // try
            // {
            //     User? user = await _context.Users.Where(u => u.Email == userEmail).FirstOrDefaultAsync();
            //     if(user != default)
            //     {
            //         var avaliablelike = _context.Likes.Where(l => l.UserId == user.Id && l.VideoId == videoId).FirstOrDefault();
            //         if (avaliablelike == default)
            //         {
            //             _context.Likes.Add(new VideoLike
            //             {
            //                 UserId = user.Id,
            //                 VideoId = videoId,
            //             });
            //             await _context.SaveChangesAsync();
            //             return Ok();
            //         }
            //         else
            //         {
            //             return BadRequest("User already liked video");
            //         }
            //     }
            //     else
            //     {
            //         return BadRequest("No user with that email exists");
            //     }

            // }
            // catch
            // {
            //     return StatusCode(500);
            // }
            return Ok();
        }

    }
}
