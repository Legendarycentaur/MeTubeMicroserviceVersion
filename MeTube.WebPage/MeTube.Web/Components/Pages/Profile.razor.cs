using MeTube.Web.Services.IServices;
using MeTube.Web.Components.Pages;
using System.Security.Claims;

namespace MeTube.Web.Components.Pages
{
    public partial class Profile
    {
        private readonly ILoginService _loginService;
        public string Email { get; set; }
        public string Password { get; set; }
        public int TotalLikedVideos { get; set; }
        public Profile(ILoginService loginService)
        {
            _loginService = loginService;
            
        }
        protected override Task OnInitializedAsync()
        {
            
            return base.OnInitializedAsync();
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try{
                    await _loginService.CheckForExistingUser();
                    int userid = int.Parse(AuthService.CurrentUser.FindFirst(ClaimTypes.NameIdentifier).Value);
                    await vm.GetUserDetails(userid);
                    await vm.GetVideosForUser(userid);
                    StateHasChanged();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            
        }


    }
}