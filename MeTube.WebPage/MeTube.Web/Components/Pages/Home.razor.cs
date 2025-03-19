using MeTube.Web.Services;
using MeTube.Web.Services.IServices;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;

namespace MeTube.Web.Components.Pages
{
    public partial class Home
    {
       string errormessage = "";
        ILoginService _userService;
        public Home( ILoginService userService) 
        {
            _userService = userService;
        }

        protected override async Task OnInitializedAsync()
        {
            await ViewModel.LoadVideosAsync();
            
          

        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await _userService.CheckForExistingUser(); // Ensure user is loaded
                var authenticatedUser = await _userService.GetAuthenticatedUser(); // Fetch the user
                errormessage = authenticatedUser.Id.ToString();
                if (authenticatedUser != null)
                {                    
                    await ViewModel.LoadRecommendedVideosAsync(authenticatedUser.Id);
                    StateHasChanged(); // Trigger UI update
                }
                else
                {
                    errormessage = "No user found?";
                }
            }
        }
    }
}