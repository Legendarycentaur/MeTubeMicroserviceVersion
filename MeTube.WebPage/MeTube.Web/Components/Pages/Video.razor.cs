// using MeTube.Web.Services;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using MeTube.Web.ViewModels;
using Microsoft.JSInterop;
using MeTube.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using MeTube.Web.Services.IServices;
using System.Security.Claims;
namespace MeTube.Web.Components.Pages
{
    public partial class Video
    {
        VideoVM vm;
        ILoginService _userService;
        public Video(VideoVM vM, ILoginService userService)
        {
            vm = vM;
            _userService = userService;
        }

        [Parameter] public int videoId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            vm.videoId = videoId;
            vm.isLikesLoaded = false;
            vm.videoUrl = "";
            vm.videoTitle = "Loading...";
            vm.videoDescription = "Loading...";
            vm.videoAuthor = "Loading ...";
            // vm.Likers = null;
            await vm.LoadCommentsAsync();
            await vm.LoadVideoData();
            
            if(AuthService.CurrentUser.IsInRole("Admin")){
                await vm.LoadLikers();
            }
            
            // await vm.LoadVideoDetails();
            // await vm.SaveToUserHistory(videoId);
            await vm.LoadLikes();
        }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _userService.CheckForExistingUser();
            }
            return base.OnAfterRenderAsync(firstRender);
            
        }
        private async Task ConfirmAndDeleteVideo(int videoId)
        {
            bool confirmed = await JS.InvokeAsync<bool>("confirm", "Are you sure you want to delete this video?");
            if (confirmed)
            {
                await vm.DeleteVideo(videoId);
                NavigationManager.NavigateTo("/");
            }
        }

        private async Task OnLikeClicked()
        {

            if (AuthService.CurrentUser == null ||
            AuthService.CurrentUser.Identity == null ||
            !AuthService.CurrentUser.Identity.IsAuthenticated)
            {
                NavigationManager.NavigateTo("/login");
                return;
            }
            await vm.ToggleLike(int.Parse(AuthService.CurrentUser.FindFirst(ClaimTypes.NameIdentifier).Value));
            await vm.LoadLikes();
            if(AuthService.CurrentUser.IsInRole("Admin")){
                await vm.LoadLikers();
            }
            StateHasChanged(); // 🚀 Uppdaterar UI
        }
    }
}