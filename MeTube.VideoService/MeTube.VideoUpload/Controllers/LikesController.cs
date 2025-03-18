using MeTube.UserService.Data;
using MeTube.VideoUpload.DTOs;
using MeTube.VideoUpload.Entities;
using MeTube.VideoUpload.Services.IServices;
using MeTube.Web.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Security.Claims;

namespace MeTube.VideoUpload.Controllers
{
    [Route("likes")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILikedUserService _likedUserService;
        /// <summary>
        /// Used for likes related operations.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="likedUserService"></param>
        public LikesController(ApplicationDbContext context, ILikedUserService likedUserService)
        {
            _context = context;
            _likedUserService = likedUserService;
        }

        /// <summary>
        /// Retrieves the like count for a video and checks if the current user has liked it.
        /// If the user is an admin, it also returns a list of users who liked the video.
        /// </summary>
        /// <param name="videoId">The ID of the video.</param>
        /// <returns>Like count, like status for the user, and optionally a list of users who liked the video.</returns>
        [HttpGet("{videoId}/likes")]
        public async Task<IActionResult> GetVideoLikes(int videoId, string? userId)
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
            
            // try {
            //     // if ( User.IsInRole("admin"))
            //     // {
            //     //     var Likes = await _context.Likes.Where(l=>l.VideoId == videoId).Include(l => l.User).ToListAsync();

            //     //     List<LikeUserDto> usersWhoLiked = new List<LikeUserDto>(); // (email, userId)

            //     //     Likes.ForEach(l => usersWhoLiked.Add(new LikeUserDto(l.User.Email,l.UserId)));

            //     //     return Ok(new VideoLikeDTO
            //     //     {
            //     //         LikeCount = likeCount,
            //     //         IsLiked = isLiked,
            //     //         LikedUsers = usersWhoLiked
            //     //     });
            //     // }
            // }
            // catch
            // {

            // }

            return Ok(new VideoLikeDTO
            {
                LikeCount = likeCount,
                IsLiked = isLiked
            });
        }

        [HttpGet("{videoId}/likers")]
        public async Task<IActionResult> GetVideoLikers(int videoId)
        {
            List<UserLike> likers = new List<UserLike>();
            IQueryable<Like> likes = _context.Likes.Where(l => l.VideoId == videoId);
            foreach (var like in likes)
            {
                Console.WriteLine("Calling api to get " + like.UserId);
                BasicUser? user = await _likedUserService.GetLikedUser(like.UserId);
                if(user != null)
                {
                    likers.Add(new UserLike(like.UserId,user.Email));
                }
                else{
                    return NotFound("User for user: "+ like.UserId+"In Video:" + like.VideoId);
                }
            }
            return Ok(likers);

        }

        /// <summary>
        /// Toggles the like status for a video. If the user has already liked it, the like is removed.
        /// Otherwise, a new like is added.
        /// </summary>
        /// <param name="videoId">The ID of the video.</param>
        /// <param name="RecieveduserId">Optional: The ID of the user liking the video (used for admin actions).</param>
        /// <returns>Updated like count and like status.</returns>
        [HttpPost("{videoId}/toggle-like")]
        // [Authorize]
        public async Task<IActionResult> ToggleLike(Like like)
        {
            // int userId = 0;
            if (like == null)
            {
                return NotFound();
                // userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            // else
            // {
            //     userId = like.UserId;
            // }
            // if (!int.TryParse(userId, out int parsedUserId))
            //     return Unauthorized("Invalid user ID");

            var existingLike = await _context.Likes.FirstOrDefaultAsync(l => l.VideoId == like.VideoId && l.UserId == like.UserId);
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
                    UserId = like.UserId,
                    VideoId = like.VideoId,
                    DateTime = DateTime.UtcNow
                });
                isNowLiked = true;
            }

            await UpdateVideoLike(like, isNowLiked);

            await _context.SaveChangesAsync();

            int updatedLikeCount = await _context.Likes.CountAsync(l => l.VideoId == like.VideoId);

            return Ok(new VideoLikeDTO
            {
                LikeCount = updatedLikeCount,
                IsLiked = isNowLiked
            });
        }

        public async Task UpdateVideoLike(Like like, bool addLike){
            Console.WriteLine("Updating video like Video:" + like.VideoId + " USerID:" + like.UserId + " AddLike:" + addLike);

            Video likedvideo = await _context.Videos.Where(video=>video.Id == like.VideoId).FirstOrDefaultAsync();
            if(!addLike && likedvideo.Likes >= 0){
                likedvideo.Likes--;
            }
            else{
                likedvideo.Likes++;
            }
            _context.Videos.Update(likedvideo);
        }
        /// <summary>
        /// Allows an admin to add a like on behalf of another user.
        /// </summary>
        /// <param name="videoId">The ID of the video to be liked.</param>
        /// <param name="userEmail">The email of the user receiving the like.</param>
        /// <returns>Success or error message.</returns>
        [HttpPost("{videoId}/adminLike")]
        [Authorize(Roles="admin")]

        public async Task<IActionResult> AddLikeForUser(Like like)
        {

            try
            {
                // User? user = await _context.Users.Where(u => u.Email == userEmail).FirstOrDefaultAsync();
                if(like.UserId != 0)
                {
                    var avaliablelike = _context.Likes.Where(l => l.UserId == like.UserId && l.VideoId == like.VideoId).FirstOrDefault();
                    if (avaliablelike == default)
                    {
                        _context.Likes.Add(new Like
                        {
                            UserId = like.UserId,
                            VideoId = like.VideoId,
                        });
                        await _context.SaveChangesAsync();
                        return Ok();
                    }
                    else
                    {
                        return BadRequest("User already liked video");
                    }
                }
                else
                {
                    return BadRequest("No user with that email exists");
                }

            }
            catch
            {
                return StatusCode(500);
            }

        }

    }
}
