using MeTube.Web.Services.IServices;

namespace MeTube.Web.Components.Layout
{
    public partial class NavMenu
    {
        private bool IsAdmin;

        private readonly ILoginService _loginService;
        public NavMenu(ILoginService loginService)
        {
            _loginService = loginService;
        }
        public async Task IsUserAdmin()
        {
            var user = await _loginService.GetAuthenticatedUser();
            if(user != null)
                IsAdmin = user.Role is "Admin";
        }

        protected override async void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                await _loginService.CheckForExistingUser();
                await IsUserAdmin();
            }
            base.OnAfterRender(firstRender);
            StateHasChanged();
        }
    }
}