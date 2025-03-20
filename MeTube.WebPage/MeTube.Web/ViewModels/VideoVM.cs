// using MeTube.Entity.DTOs;
// using MeTube.Entity.Entities;
// using MeTube.UI.Components.Pages;
// using MeTube.UI.Models;
using MeTube.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Principal;
using MeTube.Web.Services.IServices;
using static System.Net.WebRequestMethods;
using File = System.IO.File;
using MeTube.Web.Components.Pages;
using MeTube.Web.Entities;
using MeTube.Web.DTOs;
using MeTube.Entity.DTOs;
using MeTube.UI.Services.Interfaces;
// using History = MeTube.Entity.Entities.History;
// using Video = MeTube.Entity.Entities.Video;



namespace MeTube.Web.ViewModels
{
    public class VideoVM
    {
        private ILoginService _loginService;
        private IRestService _restService;
        private readonly ICommentService _commentService;
        private readonly ILikeService _likeService;
        private readonly CustomAuthenticationService _authService;

        private readonly NavigationManager _navigationManager;
        public bool isLiked { get; set; }
        public bool isLikesLoaded = false;
        public List<UserLike>? Likers { get; set; }
        public int likes { get; set; }
        public string selectedUserEmail { get; set; }
        public string addLikeAsAdminText { get; set; }
        public bool showLikers { get; set; } = false;

        public Stream videoStream { get; set; }
        public int videoId { get; set; }
        public string videoTitle = "Loading...";
        public string videoDescription = "Loading...";
        public string videoAuthor = "Loading ...";
        public string videoUrl = "";
        public List<Comment> comments { get; set; } = new();
        public string newComment = "";

        public List<Entities.Video> Videos { get; set; } = new();
        public bool IsEditModalOpen { get; private set; }
        public int EditVideoId { get; private set; }
        public string EditTitle { get; set; } = "";
        public string EditDescription { get; set; } = "";
        public int EditGenreId { get; set; }
        public string? EditMessage { get; set; }
        public Entities.Video VideoDetails;


        public int GenreId { get; set; }
        // public List<Genre> Genres { get; set; } = new();



        // public VideoVM(CustomAuthenticationService AuthService
        //     , ILoginService loginService, IRestService restService, NavigationManager navigationManager
        //     , ICommentService commentService
        //     , ILikeService likeService)
        public VideoVM(ILoginService loginService, NavigationManager navigationManager, IRestService restService, ILikeService likeService, ICommentService commentService, CustomAuthenticationService AuthService)
        {

            _authService = AuthService;
            _loginService = loginService;
            _restService = restService;
            _commentService = commentService;
            _likeService = likeService;
            _navigationManager = navigationManager;
        }
        public async Task LoadVideoData() // det görs en getsom då returnerar en video fil enligt apiet men den används inte... ???
        {
            Console.WriteLine("LoadVideoData Started");
            videoUrl =  Environment.GetEnvironmentVariable("VIDEO_API_URL") + $"/stream/{videoId}";
            Console.WriteLine(videoUrl);
            Console.WriteLine("LoadVideoData Ended");
            HttpResponseMessage response = await _restService.PostAsync("videos/getvideometadata",new List<int>{videoId});
            if (response.IsSuccessStatusCode)
            {
                var videolist = await response.Content.ReadFromJsonAsync<List<Entities.Video>>();
                videoTitle = videolist.First().Title;
                videoDescription = videolist.First().Description;
                videoAuthor = videolist.First().UserId.ToString();
                await SaveToUserHistory(videoId);
                
            //    videoUrl = $"https://localhost:5001/video/{videoId}";
            //    await LoadVideoDetails();
            }

        }

        public async Task LoadVideoDetails()
        {
            // VideoDetails = await _restService.GetAsync<Entities.Video>($"videos/videoupload/stream/{videoId}");
            // if (VideoDetails != null)
            // {
            //     videoTitle = VideoDetails.Title;
            //     videoDescription = VideoDetails.Description;
            //     videoAuthor = "Unknown"; // will have to change. 
            //     var response = await _restService.GetAsync<HttpResponseMessage>($"video/{videoId}");
            //     if (response != default && response.IsSuccessStatusCode) videoUrl = $"https://localhost:5001/video/{videoId}";
            // }
        }

        public async Task SaveToUserHistory(int videoId)
        {
            string historyUrl = $"history/add";
            var user = await _loginService.GetAuthenticatedUser();
            if (user == null) return;
            var historyEntry = Entities.History.Create(user.Id, videoId);
            await _restService.PostAsync(historyUrl, historyEntry);
        }
        //////////////////////////////////////////////////Comments/////////////////////////////////////////////////
        public async Task LoadCommentsAsync()
        {
            comments = await _commentService.GetCommentsAsync(videoId);
        }

        public async Task PostComment()
        {
            int? userid = null;
            var user =  _authService.CurrentUser;
            if (user.Identity is { IsAuthenticated: true })
            {                
                userid = int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            }

            if (!string.IsNullOrWhiteSpace(newComment) && userid !=null ) //&& _authService.CurrentUser.Identities != null)
            {
                await _commentService.PostCommentAsync(videoId, (int)userid, newComment);
                newComment = "";
                await LoadCommentsAsync();
            }
        }

        public async Task DeleteComment(int commentId)
        {
            await _commentService.DeleteCommentAsync(commentId);
            await LoadCommentsAsync();
        }


        //////////////////////////////////////////////////Likes/////////////////////////////////////////////////


        public async Task LoadLikes()
        {
            if (isLikesLoaded) return;
            VideoLikeDTO response = await _restService.GetAsync<VideoLikeDTO>($"videos/likes/{videoId}/likes");
            if (response != default)
            {
                likes = response?.LikeCount ?? 0;
                isLiked = response?.IsLiked ?? false;
                isLikesLoaded = true; // Sets islikes loaded to true so we don't reload it again
                // Likers = response?.LikedUsers ?? null;
            }
        }

        public async Task LoadLikers(){
            // if (showLikers)
            // {
                Likers = await _restService.GetAsync<List<UserLike>>($"videos/likes/{videoId}/likers");
            // }
        }


        //  ToggleLike-metoden: Hanterar både Like och Unlike i en knapp!
        public async Task ToggleLike(int currentUserId)
        {

            VideoLikeDTO? response = null;
            Like like = new Like { VideoId = videoId, UserId = currentUserId };
            response = await _likeService.ToggleLikeAsync(like);
            // response = deleteLikeUserId != null ? await _likeService.ToggleLikeAsync(like, deleteLikeUserId.ToString()) :
            //     await _likeService.ToggleLikeAsync(like, "");

            if (response == null) return;
            likes = response.LikeCount;
            isLiked = response.IsLiked;
            isLikesLoaded = false; // Force reload av likes nästa gång
            
        }

        public async Task AddLikeForUser()
        {
            var result = await _likeService.AddLikeAsAdminAsync(videoId, selectedUserEmail);
            if (result == null)
            {
                addLikeAsAdminText = "That user is not valid for this";
            }
            else
            {
                addLikeAsAdminText = "Successfully switched like for user";
            }
            isLikesLoaded = false;
            await LoadLikes();
        }

        
        public async Task DeleteVideo(int videoID)
        {
            string getUrl = $"/videos/{videoID}";
            await _restService.DeleteAsync(getUrl);
            _navigationManager.NavigateTo("/"); //Navigate away from the deleted video.
        }

        public async void ToggleCollapse()
        {
            showLikers = !showLikers;
        }

        public async Task RemoveLike(int likerUserId)
        {
            await ToggleLike(likerUserId);
            await LoadLikes();
        }



        ///////////////////////////////////////////////////Edit Window///////////////////////////////////////////////////////////
        /// <summary>
        /// Used for opening the edit window
        /// </summary>
        /// <param name="video"></param>
        public async Task OpenEditModal(Entities.Video video)
        {
            // await LoadGenresAsync();
            // EditVideoId = video.Id;
            // EditTitle = video.Title;
            // EditDescription = video.Description;
            // EditGenreId = video.GenreId;
            // IsEditModalOpen = true;
        }

        /// <summary>
        /// Used for closing the edit window
        /// </summary>
        public async void CloseModal()
        {
            IsEditModalOpen = false;
            EditMessage = null;
        }


        /// <summary>
        /// Used for updating the video metadata
        /// </summary>
        /// <returns>Success or not</returns>
        public async Task<bool> UpdateVideoMetadata()
        {
            // var updateDto = new UpdateVideoDTO
            // {
            //     Title = EditTitle,
            //     Description = EditDescription,
            //     GenreId = EditGenreId
            // };

            // var success = await _restService.UpdateVideoMetadata(EditVideoId, updateDto);
            // if (success)
            // {

            //     IsEditModalOpen = false;

            // }
            // else
            // {
            //     EditMessage = "Update failed!";
                return false;
            // }

            // _navigationManager.NavigateTo($"/video/{videoId}", forceLoad: true);
            // return success;

        }

        public async Task LoadGenresAsync()
        {
            // Genres = await _restService.GetAsync<List<Genre>>("https://localhost:5001/genre/");
        }
    }
}