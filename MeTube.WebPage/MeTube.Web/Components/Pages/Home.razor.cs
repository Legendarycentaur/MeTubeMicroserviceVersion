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
        
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            try{
                if (firstRender)
                {
                   _userService.CheckForExistingUser(); // Ensure user is loaded
                    var authenticatedUser = _userService.GetAuthenticatedUser(); // Fetch the user
                    if (authenticatedUser != null)
                    {   
                        Console.WriteLine(authenticatedUser.Id);
                        ViewModel.LoadRecommendedVideosAsync(authenticatedUser.Id);
                        StateHasChanged(); // Trigger UI update
                    }
                }
            }catch(Exception e){
                Console.WriteLine(e.Message);
            }
            return base.OnAfterRenderAsync(firstRender);
        }
    }
}